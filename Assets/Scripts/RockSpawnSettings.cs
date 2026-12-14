using UnityEngine;

// Вешается на префаб камня/руды.
// ClusterSpawner читает эти настройки у каждого префаба при спавне.
public class RockSpawnSettings : MonoBehaviour
{
    [Header("Появление")]
    [Tooltip("Относительная вероятность выбора этого префаба среди подходящих. 0 — не спавнится.")]
    [Min(0f)] public float spawnWeight = 1f;

    [Tooltip("Минимальная удалённость от точки спавна игрока")]
    [Min(0f)] public float minDistance = 0f;

    [Tooltip("Максимальная удалённость от точки спавна игрока. 9999 — без ограничения.")]
    [Min(0f)] public float maxDistance = 9999f;

    public bool CanSpawnAt(float distanceFromSpawn)
    {
        if (spawnWeight <= 0f) return false;
        if (distanceFromSpawn < minDistance) return false;
        if (distanceFromSpawn > maxDistance) return false;
        return true;
    }
}
