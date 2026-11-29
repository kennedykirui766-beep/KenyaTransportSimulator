using UnityEngine;
using UnityEngine.UI;
using KTS.Core;

namespace KTS.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        public Button playButton;
        public Button quitButton;

        void Start()
        {
            // Add click listeners to the buttons
            playButton.onClick.AddListener(OnPlayClicked);
            quitButton.onClick.AddListener(OnQuitClicked);
        }

        void OnPlayClicked()
        {
            Debug.Log("Loading Garage...");
            // We will load the Garage scene
            SceneLoader.Instance.LoadScene("Garage");
        }

        void OnQuitClicked()
        {
            Debug.Log("Quitting Game...");
            Application.Quit();
            
            // This stops play mode in the Unity Editor
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}