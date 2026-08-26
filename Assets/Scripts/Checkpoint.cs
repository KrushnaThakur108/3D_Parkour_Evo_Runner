using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        CheckpointManager.Instance.SetCheckpoint(respawnPoint);

        Debug.Log("Checkpoint reached: " + gameObject.name);
    }

}
