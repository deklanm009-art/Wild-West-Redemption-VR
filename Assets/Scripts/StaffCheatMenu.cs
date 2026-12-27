using UnityEngine;

public class StaffCheatMenu : MonoBehaviour
{
    public bool isStaff = false;
    public bool godMode = false;

    private bool menuOpen = false;

    void OnGUI()
    {
        if (!isStaff) return;

        if (GUI.Button(new Rect(10, 10, 120, 40), "STAFF MENU"))
        {
            menuOpen = !menuOpen;
        }

        if (!menuOpen) return;

        GUI.Box(new Rect(10, 60, 220, 260), "STAFF CHEATS");

        if (GUI.Button(new Rect(20, 100, 200, 40), "Toggle God Mode"))
        {
            godMode = !godMode;
        }

        if (GUI.Button(new Rect(20, 150, 200, 40), "Restore Health"))
        {
            PlayerHealth health = FindObjectOfType<PlayerHealth>();

            if (health != null)
                health.Heal(health.maxHealth);
        }

        if (GUI.Button(new Rect(20, 200, 200, 40), "Close Menu"))
        {
            menuOpen = false;
        }

        GUI.Label(new Rect(20, 250, 200, 30),
            "God Mode: " + godMode);
    }
}
