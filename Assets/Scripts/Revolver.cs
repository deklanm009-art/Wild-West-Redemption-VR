using UnityEngine;

public class Revolver : MonoBehaviour
{
    public float damage = 25f;
    public float range = 100f;

    public void Shoot()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position,
            transform.forward, out hit, range))
        {
            Debug.Log("Shot hit: " + hit.collider.name);
        }
    }
}
