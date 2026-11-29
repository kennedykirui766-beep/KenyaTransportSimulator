using UnityEngine;

namespace KTS.Core
{
    /// <summary>
    /// Entry point for the Bootstrap scene.
    /// Initializes core managers and transitions to MainMenu.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private bool skipMenuForTesting = false;

        private void Start()
        {
            Debug.Log("[KTS] Bootstrap scene started.");

            // Ensure core managers exist.
            if (GameManager.Instance == null)
            {
                var gmObj = new GameObject("GameManager");
                gmObj.AddComponent<GameManager>();
            }

            if (SceneLoader.Instance == null)
            {
                var slObj = new GameObject("SceneLoader");
                slObj.AddComponent<SceneLoader>();
            }

            if (SaveManager.Instance == null)
            {
                var smObj = new GameObject("SaveManager");
                smObj.AddComponent<SaveManager>();
            }

            // Transition to MainMenu.
            if (skipMenuForTesting)
            {
                Debug.Log("[KTS] Skipping menu (testing mode).");
                SceneLoader.Instance.LoadScene("TestDriving");
            }
            else
            {
                SceneLoader.Instance.LoadMainMenu();
            }
        }
    }
}