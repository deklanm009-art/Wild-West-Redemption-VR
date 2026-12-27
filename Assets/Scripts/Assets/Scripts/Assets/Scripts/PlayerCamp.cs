
using UnityEngine;

public class PlayerCamp : MonoBehaviour
{
    public float health = 100f;
    public float stamina = 100f;

    public void Sleep()
    {
        health = Mathf.Min(100f, health + 30f);
        stamina = 100f;

        Debug.Log("You slept at camp!");
        Debug.Log("Health and stamina restored.");
    }

    public void SetCamp()
    {
        Debug.Log("Camp established!");
    }
}
