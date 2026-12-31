using Game;
using PrimeTween;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// This component is responsible for displaying the UI when the game ends. It provides the player with options
    /// to restart the game or quit. This component manages the flow of the menu only, which means that other scripts
    /// have to handle themselves when the game ends (or the <see cref="GameManager"/> doing it for them).
    /// </summary>
    public class EndgameUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;

        [Header("UI")]
        [SerializeField] private CanvasGroup menu;
        [SerializeField] private TextMeshProUGUI gameResultText;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button exitButton;

        private RestrictInterfaceSelection restrictor;

        private void Awake()
        {
            AddButtonCallbacks();
            
            // Set the initial state of the UI.
            menu.alpha = 0f;
            menu.blocksRaycasts = false;
            menu.interactable = false;

            // Create a new instance. We will use it to restrict the UI selection
            // when the game is over.
            restrictor = new();
        }

        private void OnEnable()
        {
            // Subscribe to events.
            gameManager.OnGameOver += OnGameOver;
        }

        private void OnDisable()
        {
            // Unsubscribe from events.
            gameManager.OnGameOver -= OnGameOver;
        }

        private void Update()
        {
            // Enforce any active constraint. Safe to call
            // even when we haven't started any restriction.
            restrictor.CheckConstraint();
        }

        private void AddButtonCallbacks()
        {
            restartButton.onClick.AddListener(RestartGame);
            exitButton.onClick.AddListener(ExitGame);
        }

        private void RestartGame()
        {
            // Reload the scene.
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void ExitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        /// <summary>
        /// Callback method for when the game ends.
        /// </summary>
        /// <param name="result">The outcome of the current playthrough.</param>
        private void OnGameOver(GameResult result)
        {
            menu.blocksRaycasts = true;

            Tween.Alpha(menu, 1f, 0.3f).OnComplete(() =>
            {
                menu.interactable = true;

                // Restrict UI selection to the menu buttons.
                restrictor.StartRestricting(new List<GameObject>() { restartButton.gameObject, exitButton.gameObject },
                    restartButton.gameObject);
            });

            if (result == GameResult.Win) gameResultText.SetText("You Won!");
            else if (result == GameResult.OutOfLives) gameResultText.SetText("Out Of Lives :(");
        }
    }
}
