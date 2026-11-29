using UnityEngine;

namespace KTS.Core
{
    /// <summary>
    /// Placeholder for local save/load system.
    /// Stage 1: Logs that save system is ready for implementation.
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }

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

        public void SaveGame()
        {
            Debug.Log("[KTS] SaveManager: Save requested. Local save implementation pending Stage 2+.");
        }

        public void LoadGame()
        {
            Debug.Log("[KTS] SaveManager: Load requested. Local save implementation pending Stage 2+.");
        }
    }
}