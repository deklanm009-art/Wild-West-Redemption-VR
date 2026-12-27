using UnityEngine;

public class WeaponShop : MonoBehaviour
{
    public int revolverPrice = 100;
    public int riflePrice = 250;

    public void BuyRevolver()
    {
        PlayerMoney money = FindObjectOfType<PlayerMoney>();

        if (money != null && money.SpendMoney(revolverPrice))
        {
            Debug.Log("You bought a revolver!");
        }
    }

    public void BuyRifle()
    {
        PlayerMoney money = FindObjectOfType<PlayerMoney>();

        if (money != null && money.SpendMoney(riflePrice))
        {
            Debug.Log("You bought a rifle!");
        }
    }
}
