using UnityEngine;
using UnityEngine.SceneManagement;

namespace KTS.Core
{
    /// <summary>
    /// Handles scene transitions. Stage 1: Basic synchronous loading.
    /// Future: Addressables-based async loading with loading screen.
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Loads a scene by name. Scene must be added to Build Settings.
        /// </summary>
        public void LoadScene(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError("[KTS] SceneLoader: Scene name is null or empty.");
                return;
            }

            Debug.Log($"[KTS] Loading scene: {sceneName}");
            SceneManager.LoadScene(sceneName);
        }

        public void LoadMainMenu()
        {
            LoadScene("MainMenu");
        }
    }
}