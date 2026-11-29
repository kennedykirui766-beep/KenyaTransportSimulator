using UnityEngine;
using UnityEngine.Events;

namespace KTS.Transportation.Contracts
{
    public class ContractManager : MonoBehaviour
    {
        public static ContractManager Instance { get; private set; }

        [Header("Active Job")]
        public TransportJob activeJob;
        public bool hasActiveJob = false;

        [Header("Available Jobs (For Testing)")]
        public TransportJob testJob; // Drag your Job_Maize asset here in the Inspector

        public UnityAction<TransportJob> OnJobAccepted;
        public UnityAction OnJobCompleted;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        // We removed the parameter to fix the Unity UI bug
        public void AcceptJob()
        {
            if (testJob != null)
            {
                activeJob = testJob;
                hasActiveJob = true;
                Debug.Log($"Accepted Job: {jobTitle()}");
                OnJobAccepted?.Invoke(activeJob);
            }
            else
            {
                Debug.LogError("No test job assigned in the ContractManager!");
            }
        }

        public void CompleteJob()
        {
            if (!hasActiveJob) return;

            Debug.Log($"Job Completed! Earned {activeJob.payment} KES");
            hasActiveJob = false;
            activeJob = null;
            OnJobCompleted?.Invoke();
        }

        private string jobTitle()
        {
            return activeJob != null ? activeJob.jobTitle : "None";
        }
    }
}