using UnityEngine;
using FishSystems;
using Player;

namespace Pickups
{
    /// <summary>
    /// A child class of <see cref="PickupBase"/> that instantly levels up a fish when eaten.
    /// This pickup is only intended for the player fish.
    /// </summary>
    public class LevelUpPickup : PickupBase
    {
        [SerializeField] private Rigidbody2D rigidbody;
        [SerializeField] private float moveSpeed = 1f;

        public override bool GetEaten(Fish other)
        {
            // Don't allow double-pickups.
            if (isBeingEaten) return false;

            // Check if the fish eating the pickup is the player by checking if there is a PlayerMovement script
            // attached to the same game object as the fish.
            bool isPlayer = other.TryGetComponent(out PlayerMovement playerMovement);
            
            // Unsuccessful attempt.
            if (!isPlayer) return false;

            // Order the prey fish to consume this pickup and then disable it and level up the prey fish.
            other.ConsumeObject(gameObject, () =>
            {
                // Since this is an instant update, we also want to update the points.
                other.LevelUp(updatePoints: true);
                gameObject.SetActive(false);
            });

            // Set the flag to disallow any other predators from getting this pickup.
            MarkAsEaten();

            return true;
        }

        private void FixedUpdate()
        {
            Vector2 movementDirection = Vector2.up;
            Vector2 movementVector = moveSpeed * Time.fixedDeltaTime * movementDirection;

            Vector2 currentPosition = rigidbody.position;

            rigidbody.MovePosition(currentPosition + movementVector);
        }
    }
}
