using UnityEngine;

public class Ore : Rock
{
    public long cost = 100; // стоимость руды в кусочке

    protected override void Harvest(Wallet wallet) // добыча
    {
        if(wallet != null) // если есть кашелек значит дрон, инче корабль
        {
            wallet.money += cost;
        }
        else { PlayerData.Instance.wallet.money += cost;}
        Debug.Log(PlayerData.Instance.wallet.money);
    } 
}
