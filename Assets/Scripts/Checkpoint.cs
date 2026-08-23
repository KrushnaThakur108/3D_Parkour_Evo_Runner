using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Player"))
            return;

        CheckpointManager checkpointManager = FindFirstObjectByType<CheckpointManager>();

        if(checkpointManager != null )
        {
            checkpointManager.SetCheckpoint(transform);
        }

    }

}
