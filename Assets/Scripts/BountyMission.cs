using UnityEngine;

public class BountyMission : MonoBehaviour
{
    public string targetName = "Outlaw Jack";
    public int reward = 100;
    public bool targetCaptured = false;

    public void CaptureTarget()
    {
        if (targetCaptured) return;

        targetCaptured = true;

        Debug.Log("Bounty captured: " + targetName);
        Debug.Log("Reward earned: $" + reward);
    }
}
