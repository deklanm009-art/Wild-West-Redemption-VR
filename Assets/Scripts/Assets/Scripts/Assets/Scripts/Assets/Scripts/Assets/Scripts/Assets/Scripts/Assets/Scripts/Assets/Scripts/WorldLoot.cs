
using UnityEngine;

public class WorldLoot : MonoBehaviour
{
    public string itemName = "Gold Nugget";
    public int quantity = 1;

    public void OnInteract()
    {
        Debug.Log("Collected " + quantity + " " + itemName);

        Destroy(gameObject);
    }
}
