using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeTree : MonoBehaviour
{
    [Header("Дерево")]
    [SerializeField] RectTransform linesContainer;
    [SerializeField] float lineThickness = 6f;
    [SerializeField] Color lineLockedColor = new Color(0.25f, 0.25f, 0.25f);
    [SerializeField] Color lineActiveColor = new Color(0.3f, 0.85f, 0.4f);

    [Header("Панель справа снизу")]
    [SerializeField] GameObject infoPanel;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] TMP_Text costText;
    [SerializeField] Button buyButton;
    [SerializeField] TMP_Text buyButtonText;

    class Link { public UpgradeNode from, to; public Image line; }

    readonly List<UpgradeNode> _nodes = new List<UpgradeNode>();
    readonly List<Link> _links = new List<Link>();
    UpgradeNode _selected;

    // Кошелёк игрока берём из PlayerData
    Wallet PlayerWallet => PlayerData.Instance != null ? PlayerData.Instance.wallet : null;

    void Start()
    {
        linesContainer.SetAsFirstSibling();
        GetComponentsInChildren(true, _nodes);

        // Восстанавливаем купленные улучшения после загрузки сцены
        var seenIDs = new HashSet<string>();
        foreach (var node in _nodes)
        {
            node.LoadPurchasedState();
            if (!seenIDs.Add(node.UpgradeID))
                Debug.LogWarning($"UpgradeTree: повторяющийся ID улучшения \"{node.UpgradeID}\". Задайте разный upgradeID у нод.", node);
        }

        foreach (var node in _nodes)
        {
            var n = node; // копия для замыкания
            n.Button.onClick.AddListener(() => Select(n));

            foreach (var parent in n.prerequisites)
                _links.Add(new Link { from = parent, to = n, line = CreateLine(parent, n) });
        }

        buyButton.onClick.AddListener(OnBuyClicked);
        infoPanel.SetActive(false);
        RefreshAll();
    }

    void Update()
    {
        // Пока панель открыта, кнопка реагирует на изменение денег
        if (infoPanel.activeSelf) RefreshBuyButton();
    }

    Image CreateLine(UpgradeNode a, UpgradeNode b)
    {
        var go = new GameObject("Line", typeof(RectTransform), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(linesContainer, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);

        Vector2 pa = ((RectTransform)a.transform).anchoredPosition;
        Vector2 pb = ((RectTransform)b.transform).anchoredPosition;
        Vector2 dir = pb - pa;

        rt.sizeDelta = new Vector2(dir.magnitude, lineThickness);
        rt.anchoredPosition = (pa + pb) * 0.5f;
        rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

        var img = go.GetComponent<Image>();
        img.raycastTarget = false;
        return img;
    }

    void Select(UpgradeNode node)
    {
        if (_selected != null) _selected.SetSelected(false);
        _selected = node;
        _selected.SetSelected(true);

        infoPanel.SetActive(true);
        titleText.text = node.title;
        descriptionText.text = node.description;
        costText.text = "Цена: " + node.cost;
        RefreshBuyButton();
    }

    void CloseInfo()
    {
        if (_selected != null) _selected.SetSelected(false);
        _selected = null;
        infoPanel.SetActive(false);
    }

    void OnBuyClicked()
    {
        var wallet = PlayerWallet;
        if (_selected == null || wallet == null || !_selected.CanPurchase) return;
        if (!wallet.SendMoney(_selected.cost)) return; // денег не хватило

        _selected.Purchase();
        RefreshAll();
    }

    void RefreshBuyButton()
    {
        if (_selected == null) return;
        var wallet = PlayerWallet;
        bool enoughMoney = wallet != null && wallet.money >= _selected.cost;
        buyButton.interactable = _selected.CanPurchase && enoughMoney;
        buyButtonText.text = _selected.IsPurchased ? "Куплено" : "Купить";
    }

    void RefreshAll()
    {
        foreach (var n in _nodes) n.Refresh();
        foreach (var l in _links)
            l.line.color = l.from.IsPurchased ? lineActiveColor : lineLockedColor;
        RefreshBuyButton();
    }

    void OnDisable()
    {
        CloseInfo();
    }
}   