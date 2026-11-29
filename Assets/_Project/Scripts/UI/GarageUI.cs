using UnityEngine;
using UnityEngine.UI;
using KTS.Core;

namespace KTS.UI
{
    public class GarageUI : MonoBehaviour
    {
        public Button driveButton;
        public Button backButton;

        void Start()
        {
            driveButton.onClick.AddListener(OnDriveClicked);
            backButton.onClick.AddListener(OnBackClicked);
        }

        void OnDriveClicked()
        {
            Debug.Log("Loading TestDriving scene...");
            SceneLoader.Instance.LoadScene("TestDriving");
        }

        void OnBackClicked()
        {
            Debug.Log("Loading Main Menu...");
            SceneLoader.Instance.LoadScene("MainMenu");
        }
    }
}