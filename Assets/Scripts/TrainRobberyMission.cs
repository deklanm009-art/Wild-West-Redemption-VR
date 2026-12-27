using UnityEngine;

public class TrainRobberyMission : MonoBehaviour
{
    public bool missionStarted;
    public bool lootCollected;
    public bool missionCompleted;

    public void StartRobbery()
    {
        missionStarted = true;
        Debug.Log("Train robbery started!");
    }

    public void CollectLoot()
    {
        if (!missionStarted) return;

        lootCollected = true;
        Debug.Log("Loot collected!");
    }

    public void Escape()
    {
        if (!lootCollected) return;

        missionCompleted = true;
        Debug.Log("Train robbery completed!");
    }
}
