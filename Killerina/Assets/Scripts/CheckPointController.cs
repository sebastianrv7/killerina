using UnityEngine;

public class CheckPointController : MonoBehaviour
{
    [SerializeField] public bool checkPointActive = false;
    [SerializeField] public GameObject checkpointPosition;

    public void ActivateCheckpoint()
    {
        CheckpointData.Activate(checkpointPosition.transform.position);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ActivateCheckpoint();
        }
         
    }
}
