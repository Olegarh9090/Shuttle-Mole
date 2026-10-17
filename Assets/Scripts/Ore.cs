using UnityEngine;

public class Ore : Rock
{
    public long count_of_ore = 100; // количество руды добваемое с кусочка
    public string ore_name; // название руды

    protected override void Harvest() // добыча
    {
        Debug.Log("Harvested");
        PlayerData.Instance.Colected_Ores[ore_name] += count_of_ore;
        Debug.Log(PlayerData.Instance.Colected_Ores[ore_name]);
    } 
}
