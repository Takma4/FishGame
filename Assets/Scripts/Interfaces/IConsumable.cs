using FishSystems;
using UnityEngine;

namespace Interfaces
{
    /// <summary>
    /// Interface to implement on every <see cref="MonoBehaviour"/> that is able to be
    /// eaten by a <see cref="Fish"/>.
    /// </summary>
    public interface IConsumable
    {
        /// <summary>
        /// Implementation of method when this object gets eaten by a <see cref="Fish"/>.
        /// </summary>
        /// <param name="other">The fish attempting to eat this instance.</param>
        public bool GetEaten(Fish other);

        /// <returns>The amount of points the fish earns by eating this consumable.</returns>
        public int GetPoints();
    }
}
