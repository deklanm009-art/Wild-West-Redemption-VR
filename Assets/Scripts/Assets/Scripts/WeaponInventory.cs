
using UnityEngine;
using System.Collections.Generic;

public class WeaponInventory : MonoBehaviour
{
    public List<string> weapons = new List<string>();

    public void AddWeapon(string weapon)
    {
        if (!weapons.Contains(weapon))
        {
            weapons.Add(weapon);
            Debug.Log("Added weapon: " + weapon);
        }
    }

    public void RemoveWeapon(string weapon)
    {
        weapons.Remove(weapon);
        Debug.Log("Removed weapon: " + weapon);
    }

    public void ShowInventory()
    {
        foreach (string weapon in weapons)
        {
            Debug.Log(weapon);
        }
    }
}
