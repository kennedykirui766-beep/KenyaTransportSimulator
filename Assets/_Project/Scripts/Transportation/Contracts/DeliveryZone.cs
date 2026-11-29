using UnityEngine;
using KTS.Transportation.Contracts;

public class DeliveryZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object entering is the Truck OR the Body
        if (other.CompareTag("PlayerTruck") || other.transform.root.CompareTag("PlayerTruck"))
        {
            if (ContractManager.Instance != null && ContractManager.Instance.hasActiveJob)
            {
                Debug.Log("<color=green>DELIVERY ZONE HIT!</color>");
                ContractManager.Instance.CompleteJob();
            }
        }
    }
}