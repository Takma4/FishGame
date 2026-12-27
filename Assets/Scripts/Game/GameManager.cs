using FishSystems;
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
        [SerializeField] private List<Fish> fishPrefabs = new();

        [Header("Spawn Zones")]
        [SerializeField] private float leftX = -10f;
        [SerializeField] private float rightX = 10f;
        [SerializeField] private float minHeight = -4f;
        [SerializeField] private float maxHeight = 4f;

        [Header("Settings")]
        [SerializeField] private int maxFish = 20;
        [SerializeField] private float spawnInterval = 6f;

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

            int randomIndex = Random.Range(0, fishPrefabs.Count);
            Fish randomFishPrefab = fishPrefabs[randomIndex];

            Fish newFish = Instantiate(randomFishPrefab);
            newFish.transform.position = new Vector2(x, y);

            spawnedFish.Add(newFish);
        }
    }
}
