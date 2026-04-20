using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 checkpointPosition;

    private PlayerHealth playerHealth;

    void Start()
    {
        checkpointPosition = transform.position;
        playerHealth = GetComponent<PlayerHealth>();
    }

    public void SetCheckpoint(Vector3 newCheckpoint)
    {
        checkpointPosition = newCheckpoint;
    }

    public void RespawnAtCheckpoint()
    {
        transform.position = checkpointPosition;

        // ❤️ restaurar vida
        if (playerHealth != null)
        {
            playerHealth.RestoreHealth();
        }
    }
}