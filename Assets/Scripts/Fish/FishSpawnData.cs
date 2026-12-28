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
        [Tooltip("How many instances born from this data set are allowed to be present at once? Set to a negative number to bypass.")]
        public int limit = -1;
        
        [Header("Schools")]
        public bool canSpawnInSchools = false;
        public int schoolMinCount = 5;
        public int schoolMaxCount = 10;
    }
}
