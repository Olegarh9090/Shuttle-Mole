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

    [Header("Дроны")]
    public int base_drone_count = 0;
    public int result_drone_count = 0;

    [Header("Улучшения")]
    [Tooltip("ID всех купленных улучшений. Живёт вместе с PlayerData между сценами.")]
    [SerializeField] List<string> purchased_upgrades = new List<string>();

    public bool IsUpgradePurchased(string id)
    {
        if (string.IsNullOrEmpty(id)) return false;
        return purchased_upgrades.Contains(id);
    }

    public void MarkUpgradePurchased(string id)
    {
        if (string.IsNullOrEmpty(id) || purchased_upgrades.Contains(id)) return;
        purchased_upgrades.Add(id);
    }

    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);   // в сцене Run уже есть живой PlayerData
            return;
        }

        if (wallet == null)
            wallet = GetComponent<Wallet>();
        if (wallet == null)
            wallet = gameObject.AddComponent<Wallet>();

        DontDestroyOnLoad(gameObject);
        Instance = this;
    }

    public void Consume_energy()
    {
        current_energy -= 1;
    }
}
