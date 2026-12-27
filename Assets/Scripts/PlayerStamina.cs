
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    public float maxStamina = 100f;
    public float stamina = 100f;
    public float drainRate = 20f;
    public float recoveryRate = 10f;

    public bool sprinting;

    void Update()
    {
        if (sprinting && stamina > 0)
        {
            stamina -= drainRate * Time.deltaTime;
        }
        else
        {
            stamina += recoveryRate * Time.deltaTime;
        }

        stamina = Mathf.Clamp(stamina, 0, maxStamina);

        if (stamina <= 0)
            sprinting = false;
    }

    public void StartSprint()
    {
        if (stamina > 0)
            sprinting = true;
    }

    public void StopSprint()
    {
        sprinting = false;
    }
}
