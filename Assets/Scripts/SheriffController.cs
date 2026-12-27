using UnityEngine;

public class SheriffController : MonoBehaviour
{
    public float detectionRange = 15f;
    public Transform player;

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionRange)
        {
            WantedSystem wanted =
                player.GetComponent<WantedSystem>();

            if (wanted != null && wanted.wantedLevel > 0)
            {
                Debug.Log("Sheriff: Stop right there, outlaw!");
            }
        }
    }
}
