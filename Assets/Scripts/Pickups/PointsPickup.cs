using FishSystems;
using Player;
using UnityEngine;

namespace Pickups
{
    /// <summary>
    /// This pickup awards the player level up points when eaten.
    /// </summary>
    public class PointsPickup : PickupBase
    {
        [SerializeField, Min(1)] private int points;

        public override bool GetEaten(Fish other)
        {
            // Only the player's fish (hopefully) has a PlayerMovement script attached.
            if (other.TryGetComponent(out PlayerMovement _))
            {
                // Make the fish consume this pickup.
                other.ConsumeObject(gameObject, () =>
                {
                    // Since we've established that 'other' belongs to the player, award the fish points.
                    other.AwardPoints(points);

                    // Disable this game object.
                    gameObject.SetActive(false);
                });


                // Successful attempt.
                return true;
            }
            // Not the player's fish - cannot eat.
            else return false;
        }
    }
}
