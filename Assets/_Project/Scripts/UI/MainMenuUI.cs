using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Use SceneManager directly

namespace KTS.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        void Start()
        {
            Debug.Log("Main Menu Script Initialized");

            // Find all buttons in the scene
            Button[] allButtons = FindObjectsByType<Button>(FindObjectsSortMode.None);

            foreach (Button btn in allButtons)
            {
                if (btn.name == "PlayButton")
                {
                    btn.onClick.AddListener(() => {
                        Debug.Log("Play Button Clicked! Loading Garage...");
                        SceneManager.LoadScene("Garage"); // Direct load
                    });
                }
                else if (btn.name == "QuitButton")
                {
                    btn.onClick.AddListener(() => {
                        Debug.Log("Quit Button Clicked!");
                        Application.Quit();
                        #if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying = false;
                        #endif
                    });
                }
            }
        }
    }
}