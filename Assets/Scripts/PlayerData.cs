using UnityEngine;
using System.Collections.Generic;

// Класс для хранения данных об игроке и его прокачке
public class PlayerData : MonoBehaviour
{
    // Глобальная ссылка. Из любого скрипта: PlayerData.Instance
    public static PlayerData Instance { get; private set; }
    
    public Dictionary<string, long> Colected_Ores = new Dictionary<string, long>() // словарь для хранения всех руд.
    {
        {"Iron", 0}
    };

    public float moveSpeed = 5f;


    void Awake()
    {
        DontDestroyOnLoad(gameObject); // закрепляем, чтоб при замени сцены не пропал
        Instance = this;  // Назначаем этот объект глобальным
    }

}
