using UnityEngine;

namespace KTS.Transportation.Contracts
{
    [CreateAssetMenu(fileName = "NewJob", menuName = "KTS/Transport Job")]
    public class TransportJob : ScriptableObject
    {
        public string jobTitle = "Transport Maize";
        public string pickupLocation = "Nairobi";
        public string dropoffLocation = "Nakuru";
        public float cargoWeight = 500f;
        public int payment = 15000; // In virtual KES
    }
}