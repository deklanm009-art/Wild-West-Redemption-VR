using UnityEngine;

public class NighttimeSecret : MonoBehaviour
{
    public bool secretUnlocked = false;

    public void RelaxBeforeSleep()
    {
        if (!secretUnlocked)
        {
            secretUnlocked = true;
            Debug.Log("Achievement Unlocked: One More Night in Valentine!");
        }
    }
}
