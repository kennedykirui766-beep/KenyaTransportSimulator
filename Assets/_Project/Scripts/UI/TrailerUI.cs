using KTS.Vehicles.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KTS.UI
{
    public class TrailerUI : MonoBehaviour
    {
        public TrailerController trailer;
        public Button attachButton;
        public TextMeshProUGUI buttonText;

        void Start()
        {
            if (attachButton != null)
            {
                attachButton.onClick.AddListener(OnAttachClicked);
            }
        }

        void OnAttachClicked()
        {
            if (trailer != null)
            {
                if (trailer.isAttached)
                {
                    trailer.DisconnectTrailer();
                    buttonText.text = "Attach Trailer";
                }
                else
                {
                    // Find the truck's hitch point in the scene
                    GameObject truckHitch = GameObject.Find("TruckHitch");
                    if (truckHitch != null)
                    {
                        trailer.AttachTrailer(truckHitch.transform);
                        buttonText.text = "Dettach Trailer";
                    }
                    else
                    {
                        Debug.LogError("Could not find TruckHitch in the scene!");
                    }
                }
            }
        }
    }
}