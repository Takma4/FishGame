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
        [Header("References")]
        [Tooltip("Set to null (empty) if you wish for this pickup to not move.")]
        [SerializeField] private Rigidbody2D rigidbody;
        [SerializeField] private float moveSpeed = 1f;

        protected bool isBeingEaten = false;

        private void FixedUpdate()
        {
            // No movement if there is no rigidbody attached.
            if (!rigidbody) return;

            Vector2 movementDirection = Vector2.up;
            Vector2 movementVector = moveSpeed * Time.fixedDeltaTime * movementDirection;

            Vector2 currentPosition = rigidbody.position;

            rigidbody.MovePosition(currentPosition + movementVector);
        }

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
