using UnityEngine;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

// Класс для хранения данных об игроке и его 
public class PlayerData : MonoBehaviour
{
    // Глобальная ссылка. Из любого скрипта: PlayerData.Instance
    public static PlayerData Instance { get; private set; }
    
    public Wallet wallet;
    public float moveSpeed = 0.25f;

    [Header("Энергия")]
    public float base_max_energy = 40.0f;
    public float result_max_energy = 40.0f;
    public float current_energy = 40.0f;

    [Header("Эффективность энергии")]
    public float base_energy_efect = 1.0f;
    public float result_energy_efect = 1.0f;

    [Header("Урон дронов")]
    public float base_dron_damage = 50.0f;
    public float result_dron_damage = 50.0f;

    [Header("Добыча")]
    public float additional_selary = 0f;
    public float multi_selary = 0f;

    [Header("Скорострельность")]
    public float base_attake_speed = 1.0f;
    public float result_attake_speed = 1.0f;



    
    void Awake()
    {
        if (wallet == null)
            wallet = GetComponent<Wallet>();      // если Wallet на том же объекте
        if (wallet == null)
            wallet = gameObject.AddComponent<Wallet>(); // создать компонент
        DontDestroyOnLoad(gameObject);
        Instance = this;
    }

    public void Consume_energy()
    {
        current_energy -= 1;
    }
}
