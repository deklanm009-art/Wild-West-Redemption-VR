using UnityEngine;

public class StaffHorseSpawner : MonoBehaviour
{
    public GameObject horsePrefab;

    public void SpawnHorse()
    {
        if (horsePrefab == null)
        {
            Debug.LogWarning("Horse prefab not assigned!");
            return;
        }

        Vector3 spawnPosition = transform.position
                              + transform.forward * 3f;

        Instantiate(horsePrefab, spawnPosition, Quaternion.identity);

        Debug.Log("Staff spawned a horse!");
    }
}
