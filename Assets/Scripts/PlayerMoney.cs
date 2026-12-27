using UnityEngine;

public class PlayerMoney : MonoBehaviour
{
    public int money = 50;

    public void AddMoney(int amount)
    {
        money += amount;
        Debug.Log("Money: $" + money);
    }

    public bool SpendMoney(int amount)
    {
        if (money < amount)
        {
            Debug.Log("Not enough money!");
            return false;
        }

        money -= amount;
        Debug.Log("Money remaining: $" + money);
        return true;
    }
}
