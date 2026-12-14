using System.Collections.Generic;
using UnityEngine;

public class ClusterSpawner : MonoBehaviour
{
    [Header("Префабы")]
    public List<GameObject> rockPrefabs = new List<GameObject>();

    [Header("Зона спавна")]
    public Vector2 areaSize = new Vector2(20f, 12f);
    public float cellSize = 1f;

    [Tooltip("Точка, от которой считается удалённость камней. Если пусто — позиция генератора.")]
    public Transform spawnOrigin;

    [Header("Кластеры")]
    public int clusterCount = 5;
    public int rocksPerClusterMin = 3;
    public int rocksPerClusterMax = 10;

    private HashSet<Vector2Int> occupied = new HashSet<Vector2Int>();
    private int cellsX, cellsY;

    // Кэш настроек префабов (чтобы не дёргать GetComponent на каждый камень)
    private class PrefabEntry
    {
        public GameObject prefab;
        public RockSpawnSettings settings;
    }

    private readonly List<PrefabEntry> prefabEntries = new List<PrefabEntry>();

    void Start()
    {
        SpawnClusters();
    }

    void SpawnClusters()
    {
        if (rockPrefabs.Count == 0)
        {
            Debug.LogWarning("Список префабов пуст.");
            return;
        }

        cellsX = Mathf.FloorToInt(areaSize.x / cellSize);
        cellsY = Mathf.FloorToInt(areaSize.y / cellSize);
        occupied.Clear();
        BuildPrefabEntries();

        for (int c = 0; c < clusterCount; c++)
        {
            // 1. Выбираем стартовую точку для кластера (ищем пустую)
            Vector2Int startCell = GetRandomEmptyCell();
            if (startCell.x == -1) continue; // Если места нет - пропускаем

            // 2. Создаем первый камень кластера
            if (!AddRock(startCell)) continue; // в этом месте нет подходящего префаба
            List<Vector2Int> clusterCells = new List<Vector2Int> { startCell };

            // 3. Определяем размер текущего кластера
            int targetSize = Random.Range(rocksPerClusterMin, rocksPerClusterMax + 1);

            // 4. Наращиваем кластер
            for (int i = 1; i < targetSize; i++)
            {
                // Ищем место для нового камня, прилепленного к уже существующим
                Vector2Int newCell = GetAdjacentFreeCell(clusterCells);
                
                if (newCell.x != -1 && AddRock(newCell))
                {
                    clusterCells.Add(newCell);
                }
                else
                {
                    break; // Если вокруг не осталось места (упёрлись в границу или другие камни)
                }
            }
        }
    }

    // Ищет случайную пустую клетку во всей зоне (для центра нового кластера)
    Vector2Int GetRandomEmptyCell()
    {
        for (int attempt = 0; attempt < 100; attempt++)
        {
            Vector2Int cell = new Vector2Int(
                Random.Range(0, cellsX),
                Random.Range(0, cellsY)
            );

            if (!occupied.Contains(cell)) return cell;
        }
        return new Vector2Int(-1, -1); // Не нашли
    }

    // Параметр shapeBias регулирует "округлость": 
    // 0 = хаос (как было), 1 = идеальный круг, 2+ = очень плотный комок
    Vector2Int GetAdjacentFreeCell(List<Vector2Int> clusterCells, float shapeBias = 1.5f)
    {
        List<Vector2Int> candidates = new List<Vector2Int>();

        // 1. Находим текущий центр кластера
        Vector2 center = Vector2.zero;
        foreach (var c in clusterCells) center += c;
        center /= clusterCells.Count;

        // 2. Собираем всех свободных соседей
        foreach (var cell in clusterCells)
        {
            Vector2Int[] neighbors = new Vector2Int[]
            {
                cell + Vector2Int.up,
                cell + Vector2Int.down,
                cell + Vector2Int.left,
                cell + Vector2Int.right
            };

            foreach (var n in neighbors)
            {
                if (n.x >= 0 && n.x < cellsX && n.y >= 0 && n.y < cellsY && 
                    !occupied.Contains(n) && !candidates.Contains(n))
                {
                    candidates.Add(n);
                }
            }
        }

        if (candidates.Count == 0) return new Vector2Int(-1, -1);

        // 3. Выбираем лучшего кандидата через нормальное распределение
        // Чем ближе к центру, тем меньше значение "стоимости", тем выше шанс
        float[] weights = new float[candidates.Count];
        float totalWeight = 0f;

        for (int i = 0; i < candidates.Count; i++)
        {
            // Считаем расстояние от кандидата до центра
            float distToCenter = Vector2.Distance(candidates[i], center);
            
            // Нормальное распределение: чем дальше, тем резче падает вес
            // 1.0f / (1 + dist * bias) дает плавное затухание
            weights[i] = 1.0f / Mathf.Pow(1.0f + distToCenter, shapeBias);
            totalWeight += weights[i];
        }

        // 4. Рулетка для выбора взвешенного случайного
        float randomVal = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < candidates.Count; i++)
        {
            cumulative += weights[i];
            if (randomVal <= cumulative)
            {
                return candidates[i];
            }
        }

        return candidates[candidates.Count - 1]; // fallback
    }

    void BuildPrefabEntries()
    {
        prefabEntries.Clear();
        foreach (var prefab in rockPrefabs)
        {
            if (prefab == null) continue;
            prefabEntries.Add(new PrefabEntry
            {
                prefab = prefab,
                settings = prefab.GetComponent<RockSpawnSettings>()
            });
        }
    }

    // Создает камень в нужной клетке.
    // Возвращает false, если для этой удалённости нет ни одного подходящего префаба.
    bool AddRock(Vector2Int cell)
    {
        float originX = transform.position.x - areaSize.x / 2f;
        float originY = transform.position.y - areaSize.y / 2f;

        Vector2 worldPos = new Vector2(
            originX + (cell.x + 0.5f) * cellSize,
            originY + (cell.y + 0.5f) * cellSize
        );

        Vector2 distanceOrigin = spawnOrigin != null
            ? (Vector2)spawnOrigin.position
            : (Vector2)transform.position;

        GameObject prefab = PickPrefab(Vector2.Distance(worldPos, distanceOrigin));
        if (prefab == null) return false;

        occupied.Add(cell);
        Instantiate(prefab, worldPos, Quaternion.identity, transform);
        return true;
    }

    // Взвешенный выбор префаба среди тех, чей диапазон дистанции подходит
    GameObject PickPrefab(float distanceFromSpawn)
    {
        float totalWeight = 0f;
        for (int i = 0; i < prefabEntries.Count; i++)
        {
            if (!IsAllowed(prefabEntries[i], distanceFromSpawn)) continue;
            totalWeight += WeightOf(prefabEntries[i]);
        }

        if (totalWeight <= 0f) return null;

        float roll = Random.value * totalWeight;
        for (int i = 0; i < prefabEntries.Count; i++)
        {
            if (!IsAllowed(prefabEntries[i], distanceFromSpawn)) continue;

            roll -= WeightOf(prefabEntries[i]);
            if (roll <= 0f) return prefabEntries[i].prefab;
        }

        // Страховка от погрешности float
        for (int i = prefabEntries.Count - 1; i >= 0; i--)
            if (IsAllowed(prefabEntries[i], distanceFromSpawn))
                return prefabEntries[i].prefab;

        return null;
    }

    // Префаб без настроек считается доступным везде с весом 1
    bool IsAllowed(PrefabEntry entry, float distanceFromSpawn)
    {
        return entry.settings == null || entry.settings.CanSpawnAt(distanceFromSpawn);
    }

    float WeightOf(PrefabEntry entry)
    {
        return entry.settings != null ? entry.settings.spawnWeight : 1f;
    }

    // Генератор чисел с нормальным распределением (среднее 0, отклонение 1)
    float NextGaussian()
    {
        float u1 = 1.0f - Random.value; // не допускаем 0
        float u2 = 1.0f - Random.value;
        return Mathf.Sqrt(-2.0f * Mathf.Log(u1)) * Mathf.Sin(2.0f * Mathf.PI * u2);
    }

    // подсветка зоны генерации для редактора
    public Color gizmoColor = new Color(1f, 1f, 0f, 0.4f); // жёлтый, полупрозрачный
    void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        // Рисуем рамку вокруг позиции объекта
        Gizmos.DrawWireCube(transform.position, new Vector3(areaSize.x, areaSize.y, 0f));
    }
}