using UnityEngine;

public class MissionManager : MonoBehaviour
{
    public string missionName = "First Bounty";
    public bool missionCompleted = false;

    public void CompleteMission()
    {
        missionCompleted = true;
        Debug.Log("Mission Completed: " + missionName);
    }

    public void StartMission()
    {
        missionCompleted = false;
        Debug.Log("Mission Started: " + missionName);
    }
}
