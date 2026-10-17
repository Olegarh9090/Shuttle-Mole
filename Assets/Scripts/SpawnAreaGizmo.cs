using UnityEngine;

public class SpawnAreaGizmo : MonoBehaviour
{
    public Vector2 areaSize = new Vector2(20f, 12f); // ширина и высота зоны спавна
    public Color gizmoColor = new Color(1f, 1f, 0f, 0.4f); // жёлтый, полупрозрачный

    void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        // Рисуем рамку вокруг позиции объекта
        Gizmos.DrawWireCube(transform.position, new Vector3(areaSize.x, areaSize.y, 0f));
    }
}