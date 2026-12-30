using FishSystems;
using Globals;
using Player;
using PrimeTween;
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game
{
    public enum GameResult
    {
        Win, OutOfLives
    }

    /// <summary>
    /// This component manages the flow of the game and spawns fish.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class GameManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerMovement player;
        [SerializeField] private List<FishSpawnLevel> fishLevels = new();
        [SerializeField] private Transform respawnPoint;
        [SerializeField] private Transform respawnTargetPoint;

        [Header("Spawn Zones")]
        [SerializeField] private float leftX = -10f;
        [SerializeField] private float rightX = 10f;
        [SerializeField] private float minHeight = -4f;
        [SerializeField] private float maxHeight = 4f;

        [Header("Spawning")]
        [SerializeField] private int maxFish = 20;
        [SerializeField] private float spawnInterval = 6f;
        [SerializeField] private float respawnDelay = 1.3f;

        [Header("Lives")]
        [SerializeField] private int startingLives = 3;

        [Header("Player Respawning")]
        [SerializeField] private float throwBackAnimationDuration = 2f;
        [SerializeField] private Ease throwBackAnimationEase = Ease.InOutBack;

        private float spawnTimer = 0f;

        private int currentLives = 0;
        private int playerScaleLevel;
        private bool isFinalLevel = false;

        private List<Fish> spawnedFish = new();
        
        /// <summary>
        /// A dictionary mapping a spawned fish to the <see cref="FishSpawnData"/> it was produced from.
        /// </summary>
        private Dictionary<Fish, FishSpawnData> fishDataSets = new();
        
        /// <summary>
        /// A dictionary mapping the amount of spawned instances present for each <see cref="FishSpawnData"/>.
        /// </summary>
        private Dictionary<FishSpawnData, int> dataSetsCounts = new();
        private Fish playerFish;

        /// <summary>
        /// Static event for when the player's lives amount changes.
        /// </summary>
        /// <remarks>
        /// Value is the new lives count.
        /// </remarks>
        public static event Action<int> OnLivesChanged;

        /// <summary>
        /// Event that gets invoked when the game is over.
        /// </summary>
        /// <remarks>
        /// Value is the outcome of the current playthrough.
        /// </remarks>
        public event Action<GameResult> OnGameOver;

        private void Awake()
        {
            // Grab the fish from the player movement script.
            playerFish = player.GetComponent<Fish>();

            // Subscribe to event.
            playerFish.OnScaleLevelChanged += OnPlayerScaleLevelChanged;

            // Initialize the dictionary by adding a key for every data and setting the count to 0.
            foreach (FishSpawnLevel level in fishLevels)
            {
                foreach (FishSpawnData data in level.SpawnData)
                {
                    dataSetsCounts.Add(data, 0);
                }
            }

            // Initialize the player's lives.
            currentLives = startingLives;
        }

        private void Start()
        {
            // Invoke the event on Start() instead of Awake()
            // so that other scripts can subscribe on their Awake() and still
            // receive the callback.
            OnLivesChanged?.Invoke(currentLives);
        }

        private void OnEnable()
        {
            // Subscribe to event.
            Fish.OnFishEaten += OnAnyFishEaten;
        }

        private void OnDisable()
        {
            // Unsubscribe from event.
            Fish.OnFishEaten -= OnAnyFishEaten;
        }

        private void OnDestroy()
        {
            // Unsubscribe from event.
            playerFish.OnScaleLevelChanged -= OnPlayerScaleLevelChanged;
        }

        private void Update()
        {
            TickSpawnTimer();
        }

        /// <summary>
        /// Callback method for when the player's scale level changes.
        /// </summary>
        /// <param name="level">The new scale level.</param>
        private void OnPlayerScaleLevelChanged(int level)
        {
            playerScaleLevel = level;

            isFinalLevel = playerScaleLevel >= fishLevels.Count;
        }

        /// <summary>
        /// Callback method for when any fish <paramref name="victim"/> gets eaten by another fish <paramref name="prey"/>.
        /// </summary>
        /// <param name="victim">The fish that was eaten.</param>
        /// <param name="prey">The fish that ate <paramref name="victim"/>.</param>
        private void OnAnyFishEaten(Fish victim, Fish prey)
        {
            // If the fish that was eaten belongs to the player, respawn.
            if (victim == playerFish)
            {
                // Reset the player's position.
                playerFish.transform.position = respawnPoint.position;

                // Remove one life.
                currentLives--;

                // If we have no more lives.
                if (currentLives < 0)
                {
                    // Clamp the lives to 0. The FishUI script would display a negative number otherwise.
                    currentLives = 0;

                    // Move into endgame.
                    OnGameOver?.Invoke(GameResult.OutOfLives);
                }
                // Otherwise, respawn the player.
                else
                {
                    // Wait a few seconds.
                    Tween.Delay(respawnDelay, () =>
                    {
                        // Reset the state of the player's fish.
                        playerFish.Respawn();
                        playerFish.gameObject.SetActive(true);

                        // Animate towards the playing area.
                        Tween.Position(playerFish.transform, 
                            respawnTargetPoint.position, throwBackAnimationDuration, throwBackAnimationEase).OnComplete(() =>
                            {
                                // When the animation completes, enable the player's movement.
                                player.Enable();
                            });
                    });
                }

                OnLivesChanged?.Invoke(currentLives);
            }
            else
            {
                // If it was an enemy fish, destroy it and update the data.
                Destroy(victim.gameObject);
                
                // Remove the soon-to-be-destroyed fish from the spawned list.
                spawnedFish.Remove(victim);

                // Find the data this fish was spawned from and decrease the current count by one.
                FishSpawnData match = fishDataSets[victim];
                dataSetsCounts[match]--;

                // Remove the key-value pair for this fish. This dictionary holds data for active fish
                // and since this fish is no longer in play, we should remove it.
                fishDataSets.Remove(victim);

                // Check if the player has won.
                if (isFinalLevel && spawnedFish.Count <= 0)
                {
                    OnGameOver?.Invoke(GameResult.Win);
                    player.Disable();
                }
            }
        }

        /// <summary>
        /// Updates the <see cref="spawnTimer"/> and spawns a fish every <see cref="spawnInterval"/> seconds.
        /// </summary>
        private void TickSpawnTimer()
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer > spawnInterval)
            {
                SpawnFish();
                spawnTimer = 0f;
            }
        }

        /// <summary>
        /// <para>
        /// Spawns a random fish/fish school. It protects against too many fish existing at once by not spawning any more
        /// if there are currently more than <see cref="maxFish"/> in the playing area.
        /// </para>
        /// 
        /// <para>
        /// It uses the defined <see cref="fishLevels"/> to figure which fish are allowed to spawn at this point in the game.
        /// See <see cref="FishSpawnData"/>, <see cref="FishSpawnLevel"/> and the implementation of <see cref="GetRandomFish"/>
        /// for more information.
        /// </para>
        /// </summary>
        private void SpawnFish()
        {
            // Don't spawn any fish if we're at max.
            if (spawnedFish.Count >= maxFish) return;

            // Choose at random - will the fish spawn at the left side or at the right side?
            // We generate a random int (0 or 1) and check if it's 0.
            bool leftSide = Random.Range(0, 2) == 0;

            float x = leftSide ? leftX : rightX;
            float y = Random.Range(minHeight, maxHeight);

            FishSpawnData randomData = GetRandomFish();

            // We got null data - don't do anything.
            if (randomData == null) return;

            // Spawn a school if neccessary.
            if (randomData.canSpawnInSchools)
            {
                // Get a random count of the generated school count.
                int randomCount = Random.Range(randomData.schoolMinCount, randomData.schoolMaxCount + 1);
                
                // Keep two offsets. We'll spawn each fish with a small random offset
                // so they don't all spawn on top of each other.
                float xOffset = 1f;
                float yOffset = 1f;

                for (int i = 0; i < randomCount; i++)
                {
                    // Get a random prefab from the list.
                    int randomIndex = Random.Range(0, randomData.prefabs.Count);
                    Fish randomFishPrefab = randomData.prefabs[randomIndex];

                    // Generate the random offset position.
                    float randomXOffset = Random.Range(-xOffset, xOffset);
                    float randomYOffset = Random.Range(-yOffset, yOffset);

                    // Create the new fish and position it.
                    Fish newFish = Instantiate(randomFishPrefab);
                    newFish.transform.position = new Vector2(x + randomXOffset, y + randomYOffset);

                    // Add the data for each spawned fish in the school.
                    fishDataSets.Add(newFish, randomData);
                    spawnedFish.Add(newFish);
                    
                    // Increase the count for this data for each spawned fish in the school.
                    dataSetsCounts[randomData]++;
                }
            }
            // Spawn an individual fish.
            else
            {
                // Get a random prefab from the list.
                int randomIndex = Random.Range(0, randomData.prefabs.Count);
                Fish randomFishPrefab = randomData.prefabs[randomIndex];

                // Create the fish and position it.
                Fish newFish = Instantiate(randomFishPrefab);
                newFish.transform.position = new Vector2(x, y);

                // Update the data.
                spawnedFish.Add(newFish);
                fishDataSets.Add(newFish, randomData);

                // Increase the count for this data.
                dataSetsCounts[randomData]++;
            }

        }

        /// <summary>
        /// Gets a random fish spawn data from the weighted <see cref="fishLevels"/>.
        /// </summary>
        /// <returns>A random fish spawn data weighted given the player's current scale level.</returns>
        private FishSpawnData GetRandomFish()
        {
            // If the scale level is invalid, return null.
            if (playerScaleLevel < 0 || playerScaleLevel >= fishLevels.Count) return null;

            // Get the list of potential fish given the player's current scale level.
            IReadOnlyList<FishSpawnData> potentialFish = fishLevels[playerScaleLevel].SpawnData;

            // If there aren't any free potential fish we can spawn, also return null.
            if (!ContainsUsableData(potentialFish))
            {
                print("There aren't any available slots. Skipping spawn.");
                return null;
            }

            // We'll only allow n * 2 iterations until we find a suitable data.
            bool done = false;
            int iterations = 0;
            while (!done)
            {
                // Calculate the total weight.
                float totalWeight = 0f;

                foreach (FishSpawnData spawnData in potentialFish)
                {
                    totalWeight += spawnData.weight;
                }

                // Grab a random value between 0 and the total weight.
                // The idea is to create "zones" for each level.
                // For example, a fish with a weight of 70 will get picked
                // by this algorithm if the random value produced is <= 70.
                float randomValue = Random.Range(0f, totalWeight);

                foreach (FishSpawnData spawnData in potentialFish)
                {
                    randomValue -= spawnData.weight;

                    if (randomValue <= 0f)
                    {
                        if (IsValidSpawnData(spawnData)) return spawnData;
                        else break;
                    }
                }

                // Break out of a potential infinite loop - allow a maximum of n * 2 iterations.
                iterations++;
                if (iterations >= potentialFish.Count * 2) done = true;
            }

            // Fallback - return nothing.
            return null;
        }

        /// <summary>
        /// Checks if there's any instance inside <paramref name="spawnData"/> that either has no limit
        /// or the spawned fish are under it.
        /// </summary>
        /// <param name="spawnData">The list of spawn data.</param>
        /// <returns>True if there's at least one <see cref="FishSpawnData"/> that either has a negative limit or 
        /// the <see cref="dataSetsCounts"/> for it is less than its limit. False otherwise.</returns>
        private bool ContainsUsableData(IReadOnlyList<FishSpawnData> spawnData)
        {
            foreach (FishSpawnData data in spawnData)
            {
                if (data.limit < 0) return true;
                if (data.limit >= 0 && dataSetsCounts[data] < data.limit) return true;
            }

            return false;
        }

        /// <summary>
        /// Checks if we should be spawning fish from the given <paramref name="spawnData"/>.
        /// </summary>
        /// <param name="spawnData">The spawn data to check.</param>
        /// <returns>
        /// True if the spawn data defines an unlimited spawn rate or if we have 
        /// space for more fish from this data. False otherwise.
        /// </returns>
        private bool IsValidSpawnData(FishSpawnData spawnData)
        {
            if (spawnData.limit < 0) return true;
            
            return spawnData.limit >= 0 && dataSetsCounts[spawnData] < spawnData.limit;
        }
    }
}
