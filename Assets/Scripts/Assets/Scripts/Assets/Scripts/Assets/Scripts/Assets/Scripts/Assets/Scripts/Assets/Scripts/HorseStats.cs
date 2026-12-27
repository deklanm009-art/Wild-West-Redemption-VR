
using UnityEngine;

public class HorseStats : MonoBehaviour
{
    public float maxHealth = 100f;
    public float health = 100f;

    public float maxStamina = 100f;
    public float stamina = 100f;

    public float recoveryRate = 8f;

    void Update()
    {
        stamina += recoveryRate * Time.deltaTime;
        stamina = Mathf.Clamp(stamina, 0, maxStamina);
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        health = Mathf.Clamp(health, 0, maxHealth);

        if (health <= 0)
        {
            Debug.Log("Horse is exhausted!");
        }
    }

    public bool UseStamina(float amount)
    {
        if (stamina < amount)
            return false;

        stamina -= amount;
        return true;
    }
}
