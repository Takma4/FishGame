using FishSystems;
using Interfaces;
using UnityEngine;
using UnityEngine.U2D;

namespace Enemies
{
    /// <summary>
    /// This component is responsible for the movement of an enemy <see cref="Fish"/>.
    /// </summary>
    public class EnemyMovement : MonoBehaviour, IMovementController
    {
        public enum MovementState
        {
            Targeted, Random, Approaching
        }

        [Header("References")]
        [SerializeField] private Rigidbody2D rigidbody;
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private Fish fish;

        [Header("Settings")]
        [SerializeField] private float moveSpeed = 0.8f;
        [SerializeField] private float directionChangeInterval = 2f;
        [SerializeField] private int ignoreWorldBoundsLayer = 9;
        [SerializeField] private int normalLayer = 3;
        [Tooltip("The time required to move on from the Approaching state.")]
        [SerializeField] private float timeToStartBehaviour = 2f;

        [Header("Vision")]
        [SerializeField] private float checkInterval = 3f;
        [SerializeField] private Vector2 boxSize = Vector2.one;
        [SerializeField] private Vector2 boxOffset = Vector2.zero;

        private bool movementPaused = false;

        private MovementState currentMovementState = MovementState.Random;
        private Vector2 moveDirection;
        private float directionChangeTimer = 0f;
        private float perceptionCheckTimer = 0f;

        private Fish targetFish;

        private float approachingTimer = 0f;

        private void Awake()
        {
            // The fish initially attempts to enter the playing zone.
            currentMovementState = MovementState.Approaching;

            // Don't bump into world bounds until we're inside the game area.
            gameObject.layer = ignoreWorldBoundsLayer;

            // Pick the first movement direction.
            PickNextDirection();
        }

        private void Reset()
        {
            // Auto-grab the reference.
            rigidbody = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            // Don't do anything if the movement is paused.
            if (movementPaused) return;

            UpdatePerceptionCheckTimer();

            if (currentMovementState == MovementState.Random) UpdateRandomMovement();
            else if (currentMovementState == MovementState.Targeted) UpdateTargetedMovement();
            else if (currentMovementState == MovementState.Approaching) UpdateApproachingMovement();
        }

        private void FixedUpdate()
        {
            // Don't do anything if the movement is paused.
            if (movementPaused) return;

            // Calculate the movement vector.
            Vector2 moveVector = moveSpeed * Time.fixedDeltaTime * moveDirection;

            // Grab the current position of the rigidbody.
            Vector2 position = rigidbody.position;

            // Move the rigidbody.
            rigidbody.MovePosition(position + moveVector);
        }

        private void OnEnable()
        {
            // Listen to events.
            Fish.OnFishEaten += OnAnyFishEaten;
        }

        private void OnDisable()
        {
            // Clear event listeners.
            Fish.OnFishEaten -= OnAnyFishEaten;
        }

        /// <summary>
        /// Callback for when any fish gets eaten by another fish.
        /// </summary>
        /// <param name="victim">The fish that got eaten.</param>
        /// <param name="prey">The fish that ate <paramref name="victim"/>.</param>
        private void OnAnyFishEaten(Fish victim, Fish prey)
        {
            // If any fish ate the target fish, perfrom a new check to find another potential victim.
            // This will stop the enemy from jittering in place after its target fish is gone.
            if (victim == targetFish)
            {
                CheckForFish();
            }
        }

        /// <summary>
        /// Updates the <see cref="perceptionCheckTimer"/> and performs a check for target fish
        /// every <see cref="checkInterval"/> seconds.
        /// </summary>
        private void UpdatePerceptionCheckTimer()
        {
            // Skip while in the initial state.
            if (currentMovementState == MovementState.Approaching) return;

            perceptionCheckTimer += Time.deltaTime;

            if (perceptionCheckTimer > checkInterval)
            {
                CheckForFish();

                perceptionCheckTimer = 0f;
            }
        }

        /// <summary>
        /// Updates the <see cref="moveDirection"/> based on a timer.
        /// </summary>
        private void UpdateRandomMovement()
        {
            // Tick the timer.
            directionChangeTimer += Time.deltaTime;

            // If enough time has passed.
            if (directionChangeTimer > directionChangeInterval)
            {
                // Pick a movement direction and reset the timer.
                PickNextDirection();
                directionChangeTimer = 0f;
            }
        }

        /// <summary>
        /// Updates the <see cref="moveDirection"/> when we have a target fish to follow.
        /// </summary>
        private void UpdateTargetedMovement()
        {
            // If there is no target fish, assume we made a mistake and enter random movement mode.
            if (!targetFish)
            {
                currentMovementState = MovementState.Random;
                return;
            }

            // Get the direction towards our target.
            moveDirection = (targetFish.transform.position - transform.position).normalized;

            // Flip the sprite if moving left.
            sprite.flipX = moveDirection.x < 0;
        }

        /// <summary>
        /// Updates the <see cref="moveDirection"/> when the fish gets initialized. It moves towards the playing area.
        /// </summary>
        private void UpdateApproachingMovement()
        {
            // Approach the playing area. If we're at the left side of the screen, move right and vice versa.
            float xDir;
            if (transform.position.x < 0) xDir = 1f;
            else xDir = -1f;

            moveDirection = new(xDir, 0f);

            // Flip the sprite if moving left.
            sprite.flipX = xDir < 0f;

            // Tick the timer. When it's over, search for fish and change the fish's layer to stop ignoring world bounds.
            approachingTimer += Time.deltaTime;
            if (approachingTimer > timeToStartBehaviour)
            {
                CheckForFish();
                approachingTimer = 0f;

                gameObject.layer = normalLayer;
            }
        }

        /// <summary>
        /// Checks in a box for enemy fish. Attempts to find an easy target to follow.
        /// For that, it ranks fish inside the box zone by accounting for their distance and their growth reward (fish points).
        /// Then, it changes the <see cref="currentMovementState"/> depending on the result.
        /// </summary>
        private void CheckForFish()
        {
            // Get all colliders inside the trigger zone. Angle is 0.
            Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position + (Vector3)boxOffset, boxSize, 0f);

            bool foundAnyFish = false;
            Fish easiestTarget = null;
            float highestScore = -1;

            // Loop through each collider.
            foreach (Collider2D hit in hits)
            {
                // If this collider has a Fish component.
                if (hit.attachedRigidbody.TryGetComponent(out Fish fish))
                {
                    // Check if the fish component we obtained is the same as the enemy's fish component.
                    if (fish != this.fish)
                    {
                        // Ignore fish that our instance cannot eat.
                        if (!fish.CanEat(this.fish, fish)) continue;

                        // Any fish that is not the enemy's fish means that we have found at least one potential fish target.
                        foundAnyFish = true;

                        // Prioritize the already existing target fish, if there is one and we found it again.
                        if (targetFish == fish)
                        {
                            easiestTarget = targetFish;
                            break;
                        }

                        // Rate the distance of the other fish.
                        // The bigger the distance, the smaller the score.
                        // We want the enemy to prioritize closer fish.
                        float distanceScore = 1f - (Vector2.Distance(transform.position, fish.transform.position) / boxSize.magnitude);

                        // Grab the points of the other fish.
                        float pointsScore = fish.GetPoints();

                        // Calculate the combined score and compare to the max.
                        float combined = distanceScore + pointsScore;
                        if (combined > highestScore)
                        {
                            highestScore = combined;
                            easiestTarget = fish;
                        }
                    }
                }
            }

            // If we have a target fish, update the state and store the reference.
            if (foundAnyFish)
            {
                targetFish = easiestTarget;
                currentMovementState = MovementState.Targeted;
            }
            // Otherwise, revert to random movement.
            else
            {
                targetFish = null;
                currentMovementState = MovementState.Random;
            }
        }

        /// <summary>
        /// Picks a movement direction between (-1, -1) and (1, 1).
        /// </summary>
        private void PickNextDirection()
        {
            float x = Random.Range(-1f, 1f);
            float y = Random.Range(-1f, 1f);
            moveDirection = new(x, y);

            // Flip the sprite if moving left.
            sprite.flipX = x < 0f;
        }

        /// <summary>
        /// Enables the movement on this controller.
        /// </summary>
        public void Enable()
        {
            movementPaused = false;
            rigidbody.simulated = true;
        }

        /// <summary>
        /// Disables the movement on this controller.
        /// </summary>
        public void Disable()
        {
            movementPaused = true;
            rigidbody.simulated = false;
        }

        private void OnDrawGizmosSelected()
        {
            // Visualize the enemy search radius.
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(transform.position + (Vector3)boxOffset, boxSize);
        }
    }
}
