using FishSystems;
using Player;
using PrimeTween;
using UnityEngine;

namespace Pickups
{
    /// <summary>
    /// A child class of <see cref="PickupBase"/> that instantly levels up a fish when eaten.
    /// This pickup is only intended for the player fish.
    /// </summary>
    public class LevelUpPickup : PickupBase
    {
        public override bool GetEaten(Fish other)
        {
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

            return true;
        }
    }
}
