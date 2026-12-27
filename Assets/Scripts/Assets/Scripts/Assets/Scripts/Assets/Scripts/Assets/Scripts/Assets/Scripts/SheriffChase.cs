
using UnityEngine;

public class SheriffChase : MonoBehaviour
{
    public Transform player;
    public float chaseSpeed = 4f;
    public float detectionDistance = 20f;

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionDistance)
        {
            transform.LookAt(player);
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.position,
                chaseSpeed * Time.deltaTime
            );
        }
    }
}

