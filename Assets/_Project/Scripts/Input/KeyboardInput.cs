using UnityEngine;
using UnityEngine.InputSystem;

namespace KTS.Input
{
    public class KeyboardInput : MonoBehaviour
    {
        public static KeyboardInput Instance { get; private set; }

        public float throttleInput { get; private set; }
        public float brakeInput { get; private set; }
        public float steerInput { get; private set; }

        // This will now act as a toggle
        public bool isReverseToggled { get; private set; } = false;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            if (Keyboard.current == null) return;

            // Steering
            steerInput = 0f;
            if (Keyboard.current.aKey.isPressed) steerInput = -1f;
            if (Keyboard.current.dKey.isPressed) steerInput = 1f;

            // Throttle & Brake
            throttleInput = Keyboard.current.wKey.isPressed ? 1f : 0f;
            brakeInput = Keyboard.current.sKey.isPressed ? 1f : 0f;

            // Toggle Reverse ONLY when R is pressed down this frame
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                isReverseToggled = !isReverseToggled;
                Debug.Log("Gear shifted. Reverse: " + isReverseToggled);
            }

            // Exit
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
        }
    }
}