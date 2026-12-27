using UnityEngine;

public class BountyBoard : MonoBehaviour
{
    public string[] bounties =
    {
        "The Outlaw",
        "The Train Robber",
        "The Desert Bandit"
    };

    public void ShowBounties()
    {
        foreach (string bounty in bounties)
        {
            Debug.Log("Available bounty: " + bounty);
        }
    }

    public void AcceptBounty(int index)
    {
        if (index >= 0 && index < bounties.Length)
        {
            Debug.Log("Bounty accepted: " + bounties[index]);
        }
    }
}
