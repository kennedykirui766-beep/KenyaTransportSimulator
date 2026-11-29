using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using KTS.Transportation.Contracts;

namespace KTS.UI
{
    public class GarageUI : MonoBehaviour
    {
        void Start()
        {
            Button[] allButtons = FindObjectsByType<Button>(FindObjectsSortMode.None);

            foreach (Button btn in allButtons)
            {
                if (btn.name == "DriveButton")
                {
                    btn.onClick.AddListener(() => {
                        Debug.Log("Drive Button Clicked! Loading TestDriving...");
                        SceneManager.LoadScene("TestDriving");
                    });
                }
                else if (btn.name == "BackButton")
                {
                    btn.onClick.AddListener(() => {
                        Debug.Log("Back Button Clicked! Loading Main Menu...");
                        SceneManager.LoadScene("MainMenu");
                    });
                }
                else if (btn.name == "AcceptJobBtn") // NEW: Link the Accept Job button
                {
                    btn.onClick.AddListener(() => {
                        Debug.Log("Accept Job Button Clicked!");
                        if (ContractManager.Instance != null)
                        {
                            ContractManager.Instance.AcceptJob();
                        }
                        else
                        {
                            Debug.LogError("ContractManager is missing from the scene!");
                        }
                    });
                }
            }
        }
    }
}