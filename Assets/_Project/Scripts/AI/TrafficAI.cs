using UnityEngine;

namespace KTS.AI
{
    public class TrafficAI : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float speed = 15f; // 15 m/s is about 54 km/h
        public float despawnDistance = 600f;

        private float startZ;

        void Start()
        {
            startZ = transform.position.z;
        }

        void Update()
        {
            // Move the vehicle forward
            transform.Translate(Vector3.forward * speed * Time.deltaTime);

            // If the car goes too far down the road, teleport it back to the start
            if (transform.position.z > startZ + despawnDistance)
            {
                Vector3 resetPos = transform.position;
                resetPos.z = startZ - despawnDistance; // Wrap around
                transform.position = resetPos;
            }
        }
    }
}