using UnityEngine;
using KTS.Input;

namespace KTS.Vehicles.Common
{
    [RequireComponent(typeof(AudioSource))]
    public class EngineAudio : MonoBehaviour
    {
        [Header("Vehicle Reference")]
        public Rigidbody truckRigidbody; // Drag the Truck here in the Inspector

        [Header("Pitch Settings")]
        public float idlePitch = 0.8f;
        public float maxPitch = 2.0f;
        public float maxSpeed = 80f;

        [Header("Volume Settings")]
        public float idleVolume = 0.3f;
        public float maxVolume = 1.0f;

        private AudioSource audioSource;

        void Start()
        {
            audioSource = GetComponent<AudioSource>();

            if (audioSource != null && audioSource.clip != null)
            {
                audioSource.loop = true; // Force loop
                audioSource.Play();
                Debug.Log("<color=green>Engine Audio Initialized on Camera!</color>");
            }
        }

        void Update()
        {
            if (truckRigidbody == null || audioSource == null) return;

            // Get current speed in km/h
            float speedKmh = truckRigidbody.linearVelocity.magnitude * 3.6f;

            // Calculate pitch based on speed
            float speedPercent = Mathf.Clamp01(speedKmh / maxSpeed);
            float targetPitch = Mathf.Lerp(idlePitch, maxPitch, speedPercent);

            // If the player is pressing W (Throttle), add a little extra rev
            if (KeyboardInput.Instance != null && KeyboardInput.Instance.throttleInput > 0f)
            {
                targetPitch += 0.2f;
            }

            audioSource.pitch = Mathf.Lerp(audioSource.pitch, targetPitch, Time.deltaTime * 5f);

            // Adjust Volume
            float targetVolume = Mathf.Lerp(idleVolume, maxVolume, speedPercent);
            if (KeyboardInput.Instance != null && KeyboardInput.Instance.throttleInput > 0f)
            {
                targetVolume += 0.2f;
            }
            audioSource.volume = Mathf.Lerp(audioSource.volume, Mathf.Clamp01(targetVolume), Time.deltaTime * 5f);
        }
    }
}