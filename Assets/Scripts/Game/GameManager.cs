using FishSystems;
using Globals;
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
        [SerializeField] private List<FishSpawnLevel> fishLevels = new();

        [Header("Spawn Zones")]
        [SerializeField] private float leftX = -10f;
        [SerializeField] private float rightX = 10f;
        [SerializeField] private float minHeight = -4f;
        [SerializeField] private float maxHeight = 4f;

        [Header("Settings")]
        [SerializeField] private int maxFish = 20;
        [SerializeField] private float spawnInterval = 6f;

        [Header("Global Vars")]
        [Tooltip("Read Only Global Int")]
        [SerializeField] private GlobalInt playerScaleLevelReadOnly;

        private float spawnTimer = 0f;

        private List<Fish> spawnedFish = new();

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
            Destroy(victim.gameObject);

            spawnedFish.Remove(victim);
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

            Fish randomFishPrefab = GetRandomFish();

            // We got a null prefab - don't do anything.
            if (!randomFishPrefab) return;

            Fish newFish = Instantiate(randomFishPrefab);
            newFish.transform.position = new Vector2(x, y);

            spawnedFish.Add(newFish);
        }

        /// <summary>
        /// Gets a random fish prefab from the weighted <see cref="fishLevels"/>.
        /// </summary>
        /// <returns>A random fish prefab weighted given the player's current scale level.</returns>
        private Fish GetRandomFish()
        {
            // Grab the player's current scale level.
            int playerLevel = playerScaleLevelReadOnly.value;

            // If the scale level is invalid, return null.
            if (playerLevel < 0 || playerLevel >= fishLevels.Count) return null;

            // Get the list of potential fish given the player's current scale level.
            IReadOnlyList<FishSpawnData> potentialFish = fishLevels[playerLevel].SpawnData;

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
                    // Grab a random prefab from the list of prefabs.
                    int randomIndex = Random.Range(0, spawnData.prefabs.Count);
                    return spawnData.prefabs[randomIndex];
                }
            }

            // Fallback - return nothing.
            return null;
        }
    }
}
