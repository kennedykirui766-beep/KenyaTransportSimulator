using UnityEngine;
using UnityEngine.InputSystem;

namespace KTS.Vehicles.Common
{
    public class VehicleCamera : MonoBehaviour
    {
        public Transform target;
        public Transform cockpitTarget;
        public Transform thirdPersonTarget;

        public bool isCockpitMode = false;
        public float smoothSpeed = 5f;

        void LateUpdate()
        {
            if (target == null) return;

            // Switch Camera Mode
            if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
            {
                isCockpitMode = !isCockpitMode;
                Debug.Log("Camera mode switched. Cockpit: " + isCockpitMode);
            }

            Transform targetNode = isCockpitMode ? cockpitTarget : thirdPersonTarget;

            if (targetNode != null)
            {
                transform.position = Vector3.Lerp(transform.position, targetNode.position, Time.deltaTime * smoothSpeed);
                transform.rotation = Quaternion.Lerp(transform.rotation, targetNode.rotation, Time.deltaTime * smoothSpeed);
            }
            else
            {
                // Fallback if targets are missing
                transform.position = Vector3.Lerp(transform.position, target.position + (target.forward * -10) + (target.up * 5), Time.deltaTime * smoothSpeed);
                transform.LookAt(target);
            }
        }
    }
}