using UnityEngine;

public class WantedLevelUI : MonoBehaviour
{
    public int wantedLevel = 0;

    public void IncreaseWantedLevel()
    {
        wantedLevel = Mathf.Clamp(wantedLevel + 1, 0, 5);
    }

    public void ClearWantedLevel()
    {
        wantedLevel = 0;
    }

    void OnGUI()
    {
        GUI.Label(
            new Rect(20, 20, 250, 40),
            "WANTED LEVEL: " + wantedLevel
        );
    }
}
