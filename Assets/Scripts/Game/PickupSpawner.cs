using Pickups;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// A plain C# class that is responsible for spawning and managing the lifetime of pickups (see <see cref="PickupBase"/>).
    /// The <see cref="GameManager"/> should hold an instance of this class.
    /// </summary>
    [System.Serializable]
    public class PickupSpawner
    {
        [Header("References")]
        [SerializeField] private List<PickupSpawnData> pickupData = new();

        [Header("Spawn Zones")]
        [SerializeField] private float minX = -8f;
        [SerializeField] private float maxX = 8f;
        [SerializeField] private float height = -7f;

        [Header("Spawning")]
        [SerializeField] private float spawnInterval = 15f;

        private float spawnTimer = 0f;
        private List<PickupBase> spawnedPickups = new();

        /// <summary>
        /// Ticks the <see cref="spawnTimer"/> and spawns a pickup if <see cref="spawnInterval"/> seconds
        /// have elapsed.
        /// </summary>
        /// <param name="deltaTime">The last frame time.</param>
        public void Tick(float deltaTime)
        {
            spawnTimer += deltaTime;
            if (spawnTimer > spawnInterval)
            {
                SpawnPickup();
                spawnTimer = 0f;
            }
        }

        /// <summary>
        /// Spawns a <see cref="PickupBase"/> using a weighted system. The data is stored in <see cref="ScriptableObject"/>s that
        /// are referenced in the <see cref="pickupData"/>. See <see cref="PickupSpawnData"/> for more information.
        /// See <see cref="GetWeightedSpawnData"/> for more information on the implementation of the weighted system.
        /// </summary>
        private void SpawnPickup()
        {
            PickupSpawnData data = GetWeightedSpawnData();
            PickupBase prefab = data.RandomPrefab;

            float randomX = Random.Range(minX, maxX);
            float y = height;

            PickupBase newPickup = Object.Instantiate(prefab);
            newPickup.transform.position = new(randomX, y);
            newPickup.SetPickupSpawnerReference(this);

            spawnedPickups.Add(newPickup);
        }

        /// <summary>
        /// Destroys the <paramref name="pickup"/>'s game object and removes it from the <see cref="spawnedPickups"/>.
        /// </summary>
        /// <param name="pickup">The pickup to destroy.</param>
        public void DestroyPickup(PickupBase pickup)
        {
            Object.Destroy(pickup.gameObject);
            spawnedPickups.Remove(pickup);
        }

        /// <summary>
        /// Retrieves a <see cref="PickupSpawnData"/> using a weighted selection system. Each spawn data defines a
        /// weight. This method uses the weight of all data stored in <see cref="pickupData"/> and generates a random number
        /// between 0 and the total weight. It, then, uses this random number to pick the data. For example, in a scenario with
        /// a total weight of 100, an entry with a weight of 70 will get selected if the random value generated is less than 70.
        /// </summary>
        /// <returns>A random <see cref="PickupSpawnData"/> using a weighted selection system.</returns>
        private PickupSpawnData GetWeightedSpawnData()
        {
            // Calculate the total weight.
            float totalWeight = 0f;

            foreach (PickupSpawnData spawnData in pickupData)
            {
                totalWeight += spawnData.Weight;
            }

            // Grab a random value between 0 and the total weight.
            // The idea is to create "zones" for each data.
            // For example, a pickup with a weight of 70 will get picked
            // by this algorithm if the random value produced is <= 70.
            float randomValue = Random.Range(0f, totalWeight);

            foreach (PickupSpawnData spawnData in pickupData)
            {
                randomValue -= spawnData.Weight;

                if (randomValue <= 0f)
                {
                    return spawnData;
                }
            }

            // Fallback - return nothing.
            return null;
        }
    }
}
