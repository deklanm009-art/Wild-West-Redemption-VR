using UnityEngine;

public class HorseStable : MonoBehaviour
{
    public int horsePrice = 200;
    public GameObject horsePrefab;

    public void BuyHorse()
    {
        PlayerMoney money = FindObjectOfType<PlayerMoney>();

        if (money == null) return;

        if (money.SpendMoney(horsePrice))
        {
            if (horsePrefab != null)
            {
                Instantiate(
                    horsePrefab,
                    transform.position + transform.forward * 3f,
                    Quaternion.identity
                );

                Debug.Log("Horse purchased!");
            }
            else
            {
                Debug.LogWarning("Horse prefab is missing!");
            }
        }
    }
}
