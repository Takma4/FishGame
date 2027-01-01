using FishSystems;
using Player;
using PrimeTween;
using System;
using UnityEngine;

namespace Game
{
    public enum GameResult
    {
        Win, OutOfLives
    }

    /// <summary>
    /// This component manages the flow of the game and spawns fish.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class GameManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerMovement player;
        [SerializeField] private Transform respawnPoint;
        [SerializeField] private Transform respawnTargetPoint;

        [Header("Fish Spawning")]
        [SerializeField] private FishSpawner fishSpawner;

        [Header("Pickup Spawning")]
        [SerializeField] private PickupSpawner pickupSpawner;

        [Header("Player")]
        [SerializeField] private float respawnDelay = 1.3f;
        [SerializeField] private int startingLives = 3;

        [Header("Respawn Animation")]
        [SerializeField] private float throwBackAnimationDuration = 2f;
        [SerializeField] private Ease throwBackAnimationEase = Ease.InOutBack;

        private int currentLives = 0;
        private int playerScaleLevel;
        private bool isFinalLevel = false;
        private bool isGameOver = false;
        
        private Fish playerFish;

        /// <summary>
        /// Static event for when the player's lives amount changes.
        /// </summary>
        /// <remarks>
        /// Value is the new lives count.
        /// </remarks>
        public static event Action<int> OnLivesChanged;

        /// <summary>
        /// Event that gets invoked when the game is over.
        /// </summary>
        /// <remarks>
        /// Value is the outcome of the current playthrough.
        /// </remarks>
        public event Action<GameResult> OnGameOver;

        private void Awake()
        {
            // Grab the fish from the player movement script.
            playerFish = player.GetComponent<Fish>();

            // Subscribe to event.
            playerFish.OnScaleLevelChanged += OnPlayerScaleLevelChanged;

            fishSpawner.Initialize();

            // Initialize the player's lives.
            currentLives = startingLives;
        }

        private void Start()
        {
            // Invoke the event on Start() instead of Awake()
            // so that other scripts can subscribe on their Awake() and still
            // receive the callback.
            OnLivesChanged?.Invoke(currentLives);
        }

        private void OnEnable()
        {
            // Subscribe to event.
            Fish.OnFishEaten += OnAnyFishEaten;
        }

        private void OnDisable()
        {
            // Unsubscribe from event.
            Fish.OnFishEaten -= OnAnyFishEaten;
        }

        private void OnDestroy()
        {
            // Unsubscribe from event.
            playerFish.OnScaleLevelChanged -= OnPlayerScaleLevelChanged;
        }

        private void Update()
        {
            TickSpawnTimers();
        }

        /// <summary>
        /// Callback method for when the player's scale level changes.
        /// </summary>
        /// <param name="level">The new scale level.</param>
        private void OnPlayerScaleLevelChanged(int level)
        {
            playerScaleLevel = level;
            fishSpawner.SetPlayerScaleLevel(level);

            isFinalLevel = playerScaleLevel >= fishSpawner.AmountOfLevels;
        }

        /// <summary>
        /// Callback method for when any fish <paramref name="victim"/> gets eaten by another fish <paramref name="prey"/>.
        /// </summary>
        /// <param name="victim">The fish that was eaten.</param>
        /// <param name="prey">The fish that ate <paramref name="victim"/>.</param>
        private void OnAnyFishEaten(Fish victim, Fish prey)
        {
            // If the fish that was eaten belongs to the player, respawn.
            if (victim == playerFish)
            {
                // Reset the player's position.
                playerFish.transform.position = respawnPoint.position;

                // Remove one life.
                currentLives--;

                // If we have no more lives.
                if (currentLives < 0)
                {
                    // Clamp the lives to 0. The FishUI script would display a negative number otherwise.
                    currentLives = 0;

                    // Move into endgame.
                    OnGameOver?.Invoke(GameResult.OutOfLives);
                    isGameOver = true;
                }
                // Otherwise, respawn the player.
                else
                {
                    // Wait a few seconds.
                    Tween.Delay(respawnDelay, () =>
                    {
                        // Reset the state of the player's fish.
                        playerFish.Respawn();
                        playerFish.gameObject.SetActive(true);

                        // Animate towards the playing area.
                        Tween.Position(playerFish.transform, 
                            respawnTargetPoint.position, throwBackAnimationDuration, throwBackAnimationEase).OnComplete(() =>
                            {
                                // When the animation completes, enable the player's movement.
                                player.Enable();
                            });
                    });
                }

                OnLivesChanged?.Invoke(currentLives);
            }
            else
            {
                fishSpawner.RemoveFish(victim);

                // Check if the player has won.
                if (isFinalLevel && fishSpawner.ActiveFish <= 0)
                {
                    OnGameOver?.Invoke(GameResult.Win);
                    player.Disable();

                    isGameOver = true;
                }
            }
        }

        /// <summary>
        /// Updates the <see cref="fishSpawner"/> and <see cref="pickupSpawner"/> which will spawn
        /// fish and pickups based on their intervals. This action will be skipped if the game has ended.
        /// </summary>
        private void TickSpawnTimers()
        {
            // Don't tick any timers if the game is over.
            if (isGameOver) return;

            fishSpawner.Tick(Time.deltaTime);
            pickupSpawner.Tick(Time.deltaTime);
        }
    }
}
