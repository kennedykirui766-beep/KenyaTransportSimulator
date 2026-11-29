using UnityEngine;
using KTS.Input;

namespace KTS.Vehicles.Common
{
    [System.Serializable]
    public class WheelData
    {
        public WheelCollider collider;
        public Transform mesh;
        public bool isSteering;
        public bool isMotor;
        public bool isHandbrake;
    }

    public class VehicleController : MonoBehaviour
    {
        [Header("Wheel Setup")]
        public WheelData[] wheels;

        [Header("Engine & Drivetrain")]
        public float maxMotorTorque = 8000f;
        public float maxBrakeTorque = 10000f;
        public float maxSteerAngle = 35f;
        public float[] gearRatios = { 3.5f, 2.5f, 1.8f, 1.3f, 1.0f, 0.8f };
        public float finalDriveRatio = 3.7f;

        [Header("Physics")]
        public Vector3 centerOfMassOffset = new Vector3(0f, -1.5f, 0f);

        private Rigidbody rb;
        private int currentGear = 0;
        private float currentMotorInput = 0f;
        private float currentSteerInput = 0f;
        private float currentBrakeInput = 0f;
        private bool isEngineOn = false;

        // Read from KeyboardInput
        private bool isReverseMode = false;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            if (rb != null) rb.centerOfMass += centerOfMassOffset;
            isEngineOn = true;
        }

        void Update()
        {
            if (KeyboardInput.Instance == null) return;

            currentSteerInput = KeyboardInput.Instance.steerInput;
            float currentSpeed = rb.linearVelocity.magnitude * 3.6f; // km/h

            // Read the toggle from Input Manager
            isReverseMode = KeyboardInput.Instance.isReverseToggled;

            if (isEngineOn)
            {
                if (isReverseMode)
                {
                    // IN REVERSE: W key makes us go backwards
                    currentMotorInput = KeyboardInput.Instance.throttleInput;
                    currentBrakeInput = KeyboardInput.Instance.brakeInput;
                }
                else
                {
                    // IN DRIVE: W key goes forward, S key brakes
                    currentMotorInput = KeyboardInput.Instance.throttleInput;
                    currentBrakeInput = KeyboardInput.Instance.brakeInput;
                }

                // Automatic Gear Shifting (Forward only)
                if (!isReverseMode)
                {
                    if (currentSpeed < 10f) currentGear = 0;
                    else if (currentSpeed < 25f) currentGear = 1;
                    else if (currentSpeed < 45f) currentGear = 2;
                    else if (currentSpeed < 70f) currentGear = 3;
                    else currentGear = 4;
                }
            }
        }

        void FixedUpdate()
        {
            ApplyWheelPhysics();
        }

        private void ApplyWheelPhysics()
        {
            float gearMultiplier = gearRatios[currentGear] * finalDriveRatio;
            float targetTorque = currentMotorInput * maxMotorTorque * gearMultiplier;

            if (isReverseMode) targetTorque *= 2f; // Give reverse twice the torque to overcome friction

            // If in reverse mode, invert the torque so the wheels spin backwards
            if (isReverseMode)
            {
                targetTorque = -targetTorque;
            }

            foreach (var wheel in wheels)
            {
                if (wheel.isSteering)
                {
                    wheel.collider.steerAngle = currentSteerInput * maxSteerAngle;
                }

                if (wheel.isMotor)
                {
                    wheel.collider.motorTorque = targetTorque;
                }

                if (currentBrakeInput > 0.1f)
                {
                    wheel.collider.brakeTorque = currentBrakeInput * maxBrakeTorque;
                }
                else
                {
                    wheel.collider.brakeTorque = 0f;
                }

                // Update visual meshes
                Vector3 position;
                Quaternion rotation;
                wheel.collider.GetWorldPose(out position, out rotation);
                if (wheel.mesh != null)
                {
                    wheel.mesh.position = position;
                    wheel.mesh.rotation = rotation;
                }
            }
        }
    }
}