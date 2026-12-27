using UnityEngine;

public class StaffTeleport : MonoBehaviour
{
    public Transform player;

    public void TeleportToTown()
    {
        if (player != null)
        {
            player.position = new Vector3(0, 0, 0);
            Debug.Log("Teleported to Western Town!");
        }
    }

    public void TeleportToDesert()
    {
        if (player != null)
        {
            player.position = new Vector3(50, 0, 50);
            Debug.Log("Teleported to Desert!");
        }
    }
}
