using FishSystems;
using Game;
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
        [Tooltip("This pickup will get destroyed if its Y position goes above this value.")]
        [SerializeField] private float destroyPosition = 7f;

        private PickupSpawner pickupSpawner;
        private bool isBeingDestroyed = false;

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

        private void Update()
        {
            if (!isBeingDestroyed && (rigidbody.position.y > destroyPosition))
            {
                DestroySelf();
            }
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

        /// <summary>
        /// Informs the assigned <see cref="pickupSpawner"/> to destroy this pickup instance.
        /// Child classes of <see cref="PickupBase"/> should call this method on their 
        /// <see cref="GetEaten(Fish)"/> method, when that returns true. If there is no <see cref="pickupSpawner"/>,
        /// this method will just disable the game object.
        /// </summary>
        protected void DestroySelf()
        {
            if (pickupSpawner == null)
            {
                gameObject.SetActive(false);
                return;
            }

            pickupSpawner.DestroyPickup(this);
            isBeingDestroyed = true;
        }

        /// <summary>
        /// Update the reference for the <see cref="pickupSpawner"/>.
        /// </summary>
        /// <param name="pickupSpawner">The reference to assign.</param>
        public void SetPickupSpawnerReference(PickupSpawner pickupSpawner)
        {
            this.pickupSpawner = pickupSpawner;
        }
    }
}
