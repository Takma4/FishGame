using System.Collections.Generic;
using UnityEngine;

namespace FishSystems
{
    [CreateAssetMenu(fileName = "Fish Spawn Level", menuName = "Fish/Spawn Level")]
    public class FishSpawnLevel : ScriptableObject
    {
        [SerializeField] private List<FishSpawnData> spawnData = new();

        public IReadOnlyList<FishSpawnData> SpawnData => spawnData;
    }
}
