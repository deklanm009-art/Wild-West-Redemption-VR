using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public void SaveGame()
    {
        PlayerMoney money = FindObjectOfType<PlayerMoney>();
        PlayerHealth health = FindObjectOfType<PlayerHealth>();

        if (money != null)
            PlayerPrefs.SetInt("PlayerMoney", money.money);

        if (health != null)
            PlayerPrefs.SetFloat("PlayerHealth", health.currentHealth);

        PlayerPrefs.Save();

        Debug.Log("Game saved!");
    }

    public void LoadGame()
    {
        PlayerMoney money = FindObjectOfType<PlayerMoney>();
        PlayerHealth health = FindObjectOfType<PlayerHealth>();

        if (money != null)
            money.money = PlayerPrefs.GetInt("PlayerMoney", 50);

        if (health != null)
            health.currentHealth =
                PlayerPrefs.GetFloat("PlayerHealth", 100f);

        Debug.Log("Game loaded!");
    }
}
