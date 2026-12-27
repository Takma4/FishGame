using System.Collections.Generic;
using UnityEngine;

namespace FishSystems
{
    /// <summary>
    /// This class defines data for fish spawning giving each
    /// fish level a varying probability of spawning depending on the player's
    /// scale level.
    /// </summary>
    [System.Serializable]
    public class FishSpawnData
    {
        public List<Fish> prefabs = new();
        public float weight;
        
        [Header("Schools")]
        public bool canSpawnInSchools = false;
        public int schoolMinCount = 5;
        public int schoolMaxCount = 10;
    }
}
