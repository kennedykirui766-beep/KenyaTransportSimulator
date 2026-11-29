using UnityEngine;

namespace KTS.Core
{
    /// <summary>
    /// Central game state manager. Persists across scenes.
    /// Stage 1: Initializes basic game state and logging.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game State")]
        [SerializeField] private bool isGamePaused = false;

        public bool IsGamePaused => isGamePaused;

        private void Awake()
        {
            // Singleton pattern — only one GameManager may exist.
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            Debug.Log("[KTS] GameManager initialized. Kenya Transport Simulator foundation ready.");
        }

        private void Start()
        {
            // Placeholder for future initialization:
            // Load player profile, initialize economy, connect to backend (when available).
            Debug.Log("[KTS] Stage 1 Foundation active. No gameplay systems loaded yet.");
        }

        public void PauseGame(bool pause)
        {
            isGamePaused = pause;
            Time.timeScale = pause ? 0f : 1f;
        }
    }
}