using UnityEngine;

public class Wallet : MonoBehaviour 
{
    public long money = 0;
    public long max_space = 0; // 0 = безлимит (у игрока)
    public bool isFull => max_space > 0 && money >= max_space;

    public void AddMoney(long value)
    {
        money += value;
        if (max_space > 0 && money > max_space) money = max_space; // не переполняем
    }

    public bool SendMoney(long value)
    {
        if (money >= value)
        {
            money -= value;
            return true;
        }
        return false;
    }

    // Удобно для сдачи всей суммы сразу
    public long TakeAll()
    {
        long all = money;
        money = 0;
        return all;
    }
}