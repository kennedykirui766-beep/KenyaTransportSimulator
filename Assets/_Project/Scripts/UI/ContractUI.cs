using UnityEngine;
using TMPro;
using KTS.Transportation.Contracts;

namespace KTS.UI
{
    public class ContractUI : MonoBehaviour
    {
        public TextMeshProUGUI jobText;

        void Start()
        {
            if (ContractManager.Instance != null)
            {
                // Listen for new jobs
                ContractManager.Instance.OnJobAccepted += UpdateJobUI;
                ContractManager.Instance.OnJobCompleted += ClearJobUI;

                // CRITICAL FIX: Check if we already accepted a job in the Garage!
                if (ContractManager.Instance.hasActiveJob)
                {
                    UpdateJobUI(ContractManager.Instance.activeJob);
                }
                else
                {
                    jobText.text = "No Active Job";
                }
            }
        }

        void UpdateJobUI(TransportJob job)
        {
            if (jobText != null)
            {
                jobText.text = $"ACTIVE JOB:\n{job.jobTitle}\nTo: {job.dropoffLocation}\nReward: {job.payment} KES";
                jobText.color = Color.yellow;
            }
        }

        void ClearJobUI()
        {
            if (jobText != null)
            {
                jobText.text = "Job Completed! No Active Jobs.";
                jobText.color = Color.green;
            }
        }
    }
}