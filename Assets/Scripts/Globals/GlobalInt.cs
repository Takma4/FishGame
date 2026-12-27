using UnityEngine;

namespace Globals
{
    /// <summary>
    /// Represents a single <see cref="int"/> value stored in a <see cref="ScriptableObject"/>. You can use this in scenarios where
    /// one script needs an <see cref="int"/> produced by another script without one having a reference of the other. 
    /// They would both share a reference to one <see cref="GlobalInt"/> asset.
    /// </summary>
    [CreateAssetMenu(fileName = "Integer", menuName = "Globals/Integer")]
    public class GlobalInt : ScriptableObject
    {
        public int value;
    }
}
