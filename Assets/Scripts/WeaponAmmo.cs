using UnityEngine;

public class WeaponAmmo : MonoBehaviour
{
    public int magazineSize = 6;
    public int currentAmmo = 6;
    public bool unlimitedAmmo = false;

    public void Shoot()
    {
        if (unlimitedAmmo)
        {
            Debug.Log("Bang! Unlimited ammo!");
            return;
        }

        if (currentAmmo > 0)
        {
            currentAmmo--;
            Debug.Log("Bang! Ammo left: " + currentAmmo);
        }
        else
        {
            Debug.Log("Out of ammo! Reload!");
        }
    }

    public void Reload()
    {
        currentAmmo = magazineSize;
        Debug.Log("Reloaded!");
    }
}
