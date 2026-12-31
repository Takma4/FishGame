using FishSystems;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// A plain C# class responsible for spawning fish. The <see cref="GameManager"/> should own one
    /// instance of this class to handle the spawning of fish.
    /// </summary>
    [System.Serializable]
    public class FishSpawner
    {
        [Header("References")]
        [SerializeField] private List<FishSpawnLevel> fishLevels = new();

        [Header("Spawn Zones")]
        [SerializeField] private float leftX = -10f;
        [SerializeField] private float rightX = 10f;
        [SerializeField] private float minHeight = -4f;
        [SerializeField] private float maxHeight = 4f;

        [Header("Spawning")]
        [SerializeField] private int maxFish = 20;
        [SerializeField] private float spawnInterval = 6f;

        private int playerScaleLevel = 0;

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

        public int AmountOfLevels => fishLevels.Count;
        public int ActiveFish => spawnedFish.Count;

        /// <summary>
        /// Initializes the sub-system by creating an entry for each <see cref="FishSpawnLevel"/> in <see cref="fishLevels"/>.
        /// </summary>
        public void Initialize()
        {
            // Initialize the dictionary by adding a key for every data and setting the count to 0.
            foreach (FishSpawnLevel level in fishLevels)
            {
                foreach (FishSpawnData data in level.SpawnData)
                {
                    dataSetsCounts.Add(data, 0);
                }
            }
        }

        /// <summary>
        /// Removes the <paramref name="fish"/> from the stored data and destroys it.
        /// </summary>
        /// <param name="fish">The fish to be removed.</param>
        public void RemoveFish(Fish fish)
        {
            // Destroy the fish and update the data.
            Object.Destroy(fish.gameObject);

            // Remove the soon-to-be-destroyed fish from the spawned list.
            spawnedFish.Remove(fish);

            // Find the data this fish was spawned from and decrease the current count by one.
            FishSpawnData match = fishDataSets[fish];
            dataSetsCounts[match]--;

            // Remove the key-value pair for this fish. This dictionary holds data for active fish
            // and since this fish is no longer in play, we should remove it.
            fishDataSets.Remove(fish);
        }

        /// <summary>
        /// Updates the timer and spawns a fish if <see cref="spawnInterval"/> seconds have elapsed.
        /// </summary>
        /// <param name="deltaTime">The last frame time.</param>
        public void Tick(float deltaTime)
        {
            spawnTimer += deltaTime;
            if (spawnTimer > spawnInterval)
            {
                SpawnFish();
                spawnTimer = 0f;
            }
        }

        /// <summary>
        /// Updates the <see cref="playerScaleLevel"/>.
        /// </summary>
        /// <param name="level">The level to update to.</param>
        public void SetPlayerScaleLevel(int level)
        {
            playerScaleLevel = level;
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
                    Fish newFish = Object.Instantiate(randomFishPrefab);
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
                Fish newFish = Object.Instantiate(randomFishPrefab);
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
                Debug.Log("No usable data.");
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
