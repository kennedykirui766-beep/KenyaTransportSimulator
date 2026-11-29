using UnityEngine;
using TMPro; // We need this for TextMeshPro
using KTS.Vehicles.Common;

namespace KTS.UI
{
    public class DashboardUI : MonoBehaviour
    {
        public VehicleController vehicle;
        public TextMeshProUGUI speedText;

        void Update()
        {
            if (vehicle == null || speedText == null) return;

            // Get the Rigidbody to calculate speed
            Rigidbody rb = vehicle.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // Convert m/s to km/h
                float speedKmh = rb.linearVelocity.magnitude * 3.6f;

                // Update the text
                speedText.text = Mathf.RoundToInt(speedKmh).ToString() + " km/h";
            }
        }
    }
}