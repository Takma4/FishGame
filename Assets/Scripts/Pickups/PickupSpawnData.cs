using System.Collections.Generic;
using UnityEngine;

namespace Pickups
{
    /// <summary>
    /// This <see cref="ScriptableObject"/> defines the data necessary for a weighted pickup spawn system.
    /// </summary>
    [CreateAssetMenu(fileName = "Pickup Spawn Data", menuName = "Pickups/Spawn Data")]
    public class PickupSpawnData : ScriptableObject
    {
        [SerializeField] private List<PickupBase> pickupPrefabs = new();
        [SerializeField, Min(0f)] private float weight = 0f;

        /// <summary>
        /// Retrieves a random prefab from the prefabs list.
        /// </summary>
        public PickupBase RandomPrefab { get
            {
                if (pickupPrefabs.Count <= 0) return null;

                int randIndex = Random.Range(0, pickupPrefabs.Count);
                return pickupPrefabs[randIndex];
            }
        }

        /// <summary>
        /// Read-only list of the prefabs.
        /// </summary>
        public IReadOnlyList<PickupBase> Prefabs => pickupPrefabs;

        /// <summary>
        /// The weight of this spawn.
        /// </summary>
        public float Weight => weight;
    }
}
