using UnityEngine;
using System.Collections.Generic;

// Класс для хранения данных об игроке и его прокачке
public class PlayerData : MonoBehaviour
{
    // Глобальная ссылка. Из любого скрипта: PlayerData.Instance
    public static PlayerData Instance { get; private set; }
    
    public Wallet wallet;
    public float moveSpeed = 5f;
    public float energy = 100f;
    void Awake()
    {
        if (wallet == null)
            wallet = GetComponent<Wallet>();      // если Wallet на том же объекте
        if (wallet == null)
            wallet = gameObject.AddComponent<Wallet>(); // создать компонент
        DontDestroyOnLoad(gameObject);
        Instance = this;
    }
}
