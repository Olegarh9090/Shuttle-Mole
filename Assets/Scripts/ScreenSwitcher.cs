using System;
using UnityEngine;

public class ScreenSwitcher : MonoBehaviour
{
    [SerializeField] GameObject[] screens;   // панели экранов по порядку

    [SerializeField] GameObject root;
    [SerializeField] int startIndex = 0;

    int _current = -1;

    void Start()
    {
        Show(startIndex);
    }

    void Update()
{
    if (Input.GetKeyDown(KeyCode.Escape)) CloseAll();
}

public void CloseAll()
{
    root.SetActive(false);
}

void OnEnable()
{
    // при каждом новом открытии начинаем с первого экрана
    if (_current != -1) Show(startIndex);
}

    public void Show(int index)
    {
        if (index < 0 || index >= screens.Length) return;

        for (int i = 0; i < screens.Length; i++)
            if (screens[i] != null) screens[i].SetActive(i == index);

        _current = index;
    }

    public void Next()
    {
        if (screens.Length == 0) return;
        Show((_current + 1) % screens.Length);
    }

    public void Previous()
    {
        if (screens.Length == 0) return;
        Show((_current - 1 + screens.Length) % screens.Length);
    }
}