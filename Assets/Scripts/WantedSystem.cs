using UnityEngine;

public class WantedSystem : MonoBehaviour
{
    public int wantedLevel = 0;
    public int maximumWantedLevel = 5;

    public void IncreaseWanted()
    {
        wantedLevel = Mathf.Clamp(
            wantedLevel + 1, 0, maximumWantedLevel
        );

        Debug.Log("Wanted Level: " + wantedLevel);
    }

    public void ClearWanted()
    {
        wantedLevel = 0;
        Debug.Log("You are no longer wanted!");
    }
}
