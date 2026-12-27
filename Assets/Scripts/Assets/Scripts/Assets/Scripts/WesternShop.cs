
using UnityEngine;

public class WesternShop : MonoBehaviour
{
    public int playerMoney = 500;

    public void BuyItem(string itemName, int price)
    {
        if (playerMoney >= price)
        {
            playerMoney -= price;
            Debug.Log("Purchased: " + itemName);
            Debug.Log("Money remaining: $" + playerMoney);
        }
        else
        {
            Debug.Log("Not enough money!");
        }
    }

    public void AddMoney(int amount)
    {
        playerMoney += amount;
        Debug.Log("Money: $" + playerMoney);
    }
}
