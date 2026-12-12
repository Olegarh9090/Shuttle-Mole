using System.Collections.Generic;
using System.Security;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image), typeof(Button))]
public class UpgradeNode : MonoBehaviour
{
    [Header("Данные")]
    public string title = "Улучшение";
    [TextArea] public string description = "Описание улучшения";
    public long cost = 0;
    [Tooltip("Улучшения, которые должны быть куплены ДО этого")]
    public List<UpgradeNode> prerequisites = new List<UpgradeNode>();

    [Header("Цвета")]
    public Color lockedColor = new Color(0.35f, 0.35f, 0.35f);
    public Color availableColor = new Color(1f, 0.85f, 0.3f);
    public Color purchasedColor = new Color(0.3f, 0.85f, 0.4f);
    [Range(0.3f, 1f)] public float selectedDarken = 0.9f;

    [Header("эффект улучшения '+'")]
    public float damage_dron_bust = 0f;
    public float max_energy_bust = 0f;
    public float attake_speed_bust = 0f;

    public float additional_selary = 0f;

    [Header("эффект улучшения '*'")]

    public float damage_dron_multiple = 0f;
    public float max_energy_multiple = 0f;
    public float attake_speed_multiple = 0f;

    public bool IsPurchased { get; private set; }
    public bool IsSelected { get; private set; }
    public Button Button { get; private set; }

    Image _image;

    public bool CanPurchase
    {
        get
        {
            if (IsPurchased) return false;
            foreach (var p in prerequisites)
                if (!p.IsPurchased) return false;
            return true;
        }
    }

    void Awake()
    {
        _image = GetComponent<Image>();
        Button = GetComponent<Button>();
        Refresh();
    }

    public void Purchase()
    {
        if (!CanPurchase) return;
        IsPurchased = true;
        
        // сюда позже добавится реальный эффект улучшения
        var player = PlayerData.Instance;
        player.result_dron_damage += damage_dron_bust;
        player.result_max_energy += max_energy_bust;
        player.additional_selary += additional_selary;
    }

    public void SetSelected(bool value)
    {
        IsSelected = value;
        Refresh();
    }

    public void Refresh()
    {
        Color c;
        if (IsPurchased) c = purchasedColor;
        else if (CanPurchase) c = availableColor;
        else c = lockedColor;

        if (IsSelected) c *= selectedDarken;
        c.a = 1f;

        _image.color = c;
    }
}