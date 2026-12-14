using UnityEngine;

// Спавнит дронов в начале забега.
// Количество берётся из PlayerData.result_drone_count (база + купленные улучшения).
public class DroneSpawner : MonoBehaviour
{
    [Header("Префаб и владелец")]
    public GameObject dronePrefab;
    public Transform playerShip;

    [Header("Появление")]
    [Tooltip("Радиус, на котором дроны появляются вокруг корабля")]
    public float spawnRadius = 2.5f;

    [Tooltip("Случайный разброс угла появления, градусы")]
    public float angleJitter = 8f;

    void Start()
    {
        if (dronePrefab == null)
        {
            Debug.LogWarning("DroneSpawner: не задан dronePrefab", this);
            return;
        }

        if (playerShip == null)
            playerShip = transform;

        int count = PlayerData.Instance != null
            ? PlayerData.Instance.result_drone_count
            : 0;

        if (count <= 0) return;

        Spawn(count);
    }

    void Spawn(int count)
    {
        Vector2 center = playerShip.position;
        float step = 360f / count;

        for (int i = 0; i < count; i++)
        {
            float angle = step * i + Random.Range(-angleJitter, angleJitter);
            Vector2 offset = Quaternion.Euler(0f, 0f, angle) * Vector2.left * spawnRadius;
            Vector2 pos = center + offset;

            GameObject droneObject = Instantiate(dronePrefab, pos, Quaternion.identity);

            Drone drone = droneObject.GetComponent<Drone>();
            if (drone != null)
                drone.playerShip = playerShip;
        }
    }
}
