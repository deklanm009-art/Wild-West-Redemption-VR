using UnityEngine;

public class StaffWeaponSpawner : MonoBehaviour
{
    public GameObject weaponPrefab;

    public void SpawnWeapon()
    {
        if (weaponPrefab == null)
        {
            Debug.LogWarning("Weapon prefab not assigned!");
            return;
        }

        Vector3 position = transform.position
                         + transform.forward * 2f;

        Instantiate(weaponPrefab, position, Quaternion.identity);

        Debug.Log("Staff spawned a weapon!");
    }
}
