using FishSystems;
using Globals;
using Player;
using PrimeTween;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// This component manages the flow of the game and spawns fish.
    /// </summary>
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

        [Header("Settings")]
        [SerializeField] private int maxFish = 20;
        [SerializeField] private float spawnInterval = 6f;
        [SerializeField] private float respawnDelay = 1.3f;
        [SerializeField] private float throwBackAnimationDuration = 2f;
        [SerializeField] private Ease throwBackAnimationEase = Ease.InOutBack;

        [Header("Global Vars")]
        [Tooltip("Read Only Global Int")]
        [SerializeField] private GlobalInt playerScaleLevelReadOnly;

        private float spawnTimer = 0f;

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

        private void Awake()
        {
            // Grab the fish from the player movement script.
            playerFish = player.GetComponent<Fish>();

            // Initialize the dictionary by adding a key for every data and setting the count to 0.
            foreach (FishSpawnLevel level in fishLevels)
            {
                foreach (FishSpawnData data in level.SpawnData)
                {
                    dataSetsCounts.Add(data, 0);
                }
            }
        }

        private void OnEnable()
        {
            Fish.OnFishEaten += OnAnyFishEaten;
        }

        private void OnDisable()
        {
            Fish.OnFishEaten -= OnAnyFishEaten;
        }

        private void Update()
        {
            TickSpawnTimer();
        }

        private void OnAnyFishEaten(Fish victim, Fish prey)
        {
            if (victim == playerFish)
            {
                playerFish.transform.position = respawnPoint.position;
                Tween.Delay(respawnDelay, () =>
                {
                    playerFish.Respawn();
                    playerFish.gameObject.SetActive(true);
                    Tween.Position(playerFish.transform, 
                        respawnTargetPoint.position, throwBackAnimationDuration, throwBackAnimationEase).OnComplete(() =>
                        {
                            player.Enable();
                        });
                });
            }
            else
            {
                Destroy(victim.gameObject);
                spawnedFish.Remove(victim);

                FishSpawnData match = fishDataSets[victim];
                dataSetsCounts[match]--;

                fishDataSets.Remove(victim);
            }
        }

        private void TickSpawnTimer()
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer > spawnInterval)
            {
                SpawnFish();
                spawnTimer = 0f;
            }
        }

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

            if (randomData.canSpawnInSchools)
            {
                int randomCount = Random.Range(randomData.schoolMinCount, randomData.schoolMaxCount + 1);
                float xOffset = 1f;
                float yOffset = 1f;

                for (int i = 0; i < randomCount; i++)
                {
                    int randomIndex = Random.Range(0, randomData.prefabs.Count);
                    Fish randomFishPrefab = randomData.prefabs[randomIndex];

                    float randomXOffset = Random.Range(-xOffset, xOffset);
                    float randomYOffset = Random.Range(-yOffset, yOffset);

                    Fish newFish = Instantiate(randomFishPrefab);
                    newFish.transform.position = new Vector2(x + randomXOffset, y + randomYOffset);

                    fishDataSets.Add(newFish, randomData);
                    spawnedFish.Add(newFish);
                    
                    // Increase the count for this data for each spawned fish in the school.
                    dataSetsCounts[randomData]++;
                }
            }
            else
            {
                int randomIndex = Random.Range(0, randomData.prefabs.Count);
                Fish randomFishPrefab = randomData.prefabs[randomIndex];

                Fish newFish = Instantiate(randomFishPrefab);
                newFish.transform.position = new Vector2(x, y);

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
            // Grab the player's current scale level.
            int playerLevel = playerScaleLevelReadOnly.value;

            // If the scale level is invalid, return null.
            if (playerLevel < 0 || playerLevel >= fishLevels.Count) return null;

            // Get the list of potential fish given the player's current scale level.
            IReadOnlyList<FishSpawnData> potentialFish = fishLevels[playerLevel].SpawnData;

            // If there aren't any free potential fish we can spawn, also return null.
            if (!ContainsUsableData(potentialFish))
            {
                print("There aren't any available slots. Skipping spawn.");
                return null;
            }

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
