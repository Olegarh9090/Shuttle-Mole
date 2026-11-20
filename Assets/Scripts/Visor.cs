using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Visor : MonoBehaviour
{
    [Header("Настройки обзора (Прямоугольник)")]
    public Vector2 scanSize = new Vector2(15f, 10f); // Ширина и высота зоны
    public Vector2 scanOffset = Vector2.zero;        // Смещение зоны вперед/назад, если нужно
    public LayerMask oreLayerMask;                   // Слой, на котором лежит руда

    [Header("Приоритеты руд (чем выше в списке, тем важнее)")]
    public List<string> priorityList = new List<string> { "Gold", "Silver", "Iron" };

    // Внутренний список найденных целей (отсортированный)
    private List<Rock> currentTargets = new List<Rock>();

    // Публичное свойство для лазеров, чтобы они забирали цели
    public List<Rock> CurrentTargets => currentTargets;
    private Collider2D[] scanResults = new Collider2D[500]; // Буфер для поиска
    public static Visor Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }
    
    void Update()
    {
        ScanForOres();
    }

    void ScanForOres()
    {
        currentTargets.Clear();

        // Вычисляем центр прямоугольника с учетом смещения
        Vector2 scanCenter = (Vector2)transform.position + scanOffset;

        // Ищем все коллайдеры в прямоугольнике
        int count = Physics2D.OverlapBoxNonAlloc(scanCenter, scanSize, 0f, scanResults, oreLayerMask);

        for (int i = 0; i < count; i++)
        {
            Rock ore = scanResults[i].GetComponent<Rock>();
            if (ore != null && !currentTargets.Contains(ore))
            {
                currentTargets.Add(ore);
            }
        }
    }

    // Рисуем прямоугольную зону в редакторе
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        
        Vector3 scanCenter = transform.position + (Vector3)scanOffset;
        Vector3 boxSize = new Vector3(scanSize.x, scanSize.y, 0f);
        
        // Рисуем рамку зоны
        Gizmos.DrawWireCube(scanCenter, boxSize);
    }
}