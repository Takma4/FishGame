using FishSystems;
using Interfaces;
using UnityEngine;

namespace Pickups
{
    /// <summary>
    /// Abstract base class for all pickups.
    /// </summary>
    public abstract class PickupBase : MonoBehaviour, IConsumable
    {
        protected bool isBeingEaten = false;

        /// <summary>
        /// Method that gets called when this pickup gets eaten by a fish.
        /// </summary>
        /// <param name="other">The fish attempting to eat this pickup.</param>
        /// <returns>Whether or not the attempt was successful.</returns>
        public virtual bool GetEaten(Fish other)
        {
            return false;
        }

        /// <summary>
        /// Retrieves the points rewarded to the prey fish for eating this pickup.
        /// </summary>
        /// <returns>The points to be awarded.</returns>
        public virtual int GetPoints()
        {
            return 0;
        }

        /// <summary>
        /// Marks this pickup as eaten to disallow other fish from grabbing this pickup again.
        /// </summary>
        protected void MarkAsEaten()
        {
            isBeingEaten = true;
        }
    }
}
