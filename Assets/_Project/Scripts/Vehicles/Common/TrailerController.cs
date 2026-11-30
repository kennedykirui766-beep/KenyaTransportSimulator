using UnityEngine;
using System.Collections;

namespace KTS.Vehicles.Common
{
    [System.Serializable]
    public class TrailerWheelData
    {
        public WheelCollider collider;
        public Transform mesh;
    }

    public class TrailerController : MonoBehaviour
    {
        [Header("Trailer Settings")]
        public Transform hitchPoint;

        [Header("Truck Connection")]
        public Transform truckHitchPoint;
        public bool isAttached = false;

        [Header("Trailer Wheels")]
        public TrailerWheelData[] wheels;

        private ConfigurableJoint joint;
        private Rigidbody rb;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            if (hitchPoint == null) hitchPoint = transform;

            joint = gameObject.AddComponent<ConfigurableJoint>();
            joint.enableCollision = false;
            DisconnectTrailer();
        }

        void FixedUpdate()
        {
            foreach (var wheel in wheels)
            {
                if (wheel.collider != null && wheel.mesh != null)
                {
                    Vector3 position;
                    Quaternion rotation;
                    wheel.collider.GetWorldPose(out position, out rotation);
                    wheel.mesh.position = position;
                    wheel.mesh.rotation = rotation;
                }
            }
        }

        public void AttachTrailer(Transform truckHitch)
        {
            if (isAttached) return;

            truckHitchPoint = truckHitch;
            Rigidbody truckRb = truckHitch.GetComponentInParent<Rigidbody>();
            joint.connectedBody = truckRb;

            // 1. Teleport trailer exactly to the hitch
            rb.position = truckHitch.position;
            rb.rotation = truckHitch.rotation;

            // 2. Zero out ALL velocities (truck AND trailer)
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            if (truckRb != null)
            {
                truckRb.linearVelocity = Vector3.zero;
                truckRb.angularVelocity = Vector3.zero;
            }

            // 3. Setup the Joint
            joint.anchor = Vector3.zero;
            joint.autoConfigureConnectedAnchor = false;
            joint.connectedAnchor = Vector3.zero;

            joint.xMotion = ConfigurableJointMotion.Locked;
            joint.yMotion = ConfigurableJointMotion.Locked;
            joint.zMotion = ConfigurableJointMotion.Locked;

            joint.angularXMotion = ConfigurableJointMotion.Locked;
            joint.angularYMotion = ConfigurableJointMotion.Free; // Allow turning
            joint.angularZMotion = ConfigurableJointMotion.Locked;

            isAttached = true;

            // 4. Start the cooldown routine
            StartCoroutine(TrailerAttachCooldown(truckRb));
        }

        private IEnumerator TrailerAttachCooldown(Rigidbody truckRb)
        {
            VehicleController vc = truckRb.GetComponent<VehicleController>();

            if (vc != null)
            {
                // Turn off the truck's engine so it doesn't ghost accelerate
                vc.enabled = false;
            }

            // Wait for 0.2 seconds for the physics engine to settle the joint
            yield return new WaitForSeconds(0.2f);

            if (vc != null)
            {
                // Turn the engine back on
                vc.enabled = true;
            }

            Debug.Log("Trailer Attached! Engine re-enabled.");
        }

        public void DisconnectTrailer()
        {
            if (joint != null) joint.connectedBody = null;
            isAttached = false;
            Debug.Log("Trailer Disconnected");
        }
    }
}