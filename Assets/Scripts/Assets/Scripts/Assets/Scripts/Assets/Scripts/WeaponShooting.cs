
using UnityEngine;

public class WeaponShooting : MonoBehaviour
{
    public float damage = 25f;
    public float range = 100f;
    public Camera playerCamera;

    public void Shoot()
    {
        if (playerCamera == null) return;

        RaycastHit hit;

        if (Physics.Raycast(
            playerCamera.transform.position,
            playerCamera.transform.forward,
            out hit,
            range))
        {
            Debug.Log("Shot: " + hit.collider.name);

            hit.collider.SendMessage(
                "TakeDamage",
                damage,
                SendMessageOptions.DontRequireReceiver
            );
        }
    }
}
