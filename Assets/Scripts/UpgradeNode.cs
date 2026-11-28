using System.Collections.Generic;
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