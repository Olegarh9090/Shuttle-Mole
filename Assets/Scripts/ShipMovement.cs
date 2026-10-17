using UnityEngine;

public class ShipMovement : MonoBehaviour
{
    [Header("Движение")]
    public float moveSpeed = 5f;
    public Vector2 moveDirection = Vector2.right; // Куда летит корабль

    [Header("Проверка препятствий")]
    public LayerMask obstacleMask; // Слой, где лежат камни (Rock/Ore)
    public float checkDistance = 1.5f; // Насколько далеко корабль "видит" перед собой
    public float checkRadius = 0.4f; // Толщина корабля (радиус проверки)

    private bool isPathClear = true;

    void Update()
    {
        CheckPath();

        if (isPathClear)
        {
            // Летим вперёд
            transform.Translate(moveDirection * moveSpeed * Time.deltaTime);
        }
    }

    void CheckPath()
    {
        // Бросаем "толстый" луч (CircleCast) вперёд, чтобы учесть габариты корабля
        RaycastHit2D hit = Physics2D.CircleCast(
            transform.position,
            checkRadius,
            moveDirection,
            checkDistance,
            obstacleMask
        );

        // Если луч кого-то нашел — путь занят
        isPathClear = (hit.collider == null);
    }

    // Рисуем луч в редакторе
    void OnDrawGizmosSelected()
    {
        Gizmos.color = isPathClear ? Color.green : Color.red;
        Vector3 start = transform.position;
        Vector3 end = start + (Vector3)(moveDirection.normalized * checkDistance);
        
        // Рисуем линию и круги на концах
        Gizmos.DrawLine(start, end);
        Gizmos.DrawWireSphere(end, checkRadius);
        Gizmos.DrawWireSphere(start, checkRadius);
    }
}