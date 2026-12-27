using UnityEngine;

public class StaffManager : MonoBehaviour
{
    public bool isStaff = false;

    public void EnableGodMode()
    {
        if (!isStaff) return;

        PlayerHealth health = FindObjectOfType<PlayerHealth>();

        if (health != null)
            health.currentHealth = health.maxHealth;

        Debug.Log("Staff: God Mode activated!");
    }

    public void GiveAmmo()
    {
        if (!isStaff) return;

        WeaponAmmo ammo = FindObjectOfType<WeaponAmmo>();

        if (ammo != null)
        {
            ammo.unlimitedAmmo = true;
        }

        Debug.Log("Staff: Unlimited ammo activated!");
    }

    public void RestoreHealth()
    {
        if (!isStaff) return;

        PlayerHealth health = FindObjectOfType<PlayerHealth>();

        if (health != null)
            health.Heal(health.maxHealth);
    }
}
