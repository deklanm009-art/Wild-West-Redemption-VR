using UnityEngine;

public class SleepController : MonoBehaviour
{
    public bool isSleeping = false;

    public void Sleep()
    {
        if (!isSleeping)
        {
            isSleeping = true;
            Debug.Log("You went to sleep. Goodnight, cowboy!");
            Time.timeScale = 0f;
        }
    }

    public void WakeUp()
    {
        isSleeping = false;
        Time.timeScale = 1f;
        Debug.Log("Good morning, cowboy!");
    }
}
