using UnityEngine;

public class ShipMovement : MonoBehaviour
{
    [Header("Движение")]
    public Vector2 moveDirection = Vector2.right; // Куда летит корабль
    public GameObject background;
    public float background_speed = 0.1f; // скорость отдаления от корабля от 0 до 1 где 0 это двигается за кораблем а 1 стоит

    [Header("Проверка препятствий")]
    public LayerMask obstacleMask; // Слой, где лежат камни (Rock/Ore)
    public float checkDistance = 1.5f; // Насколько далеко корабль "видит" перед собой
    public float checkRadius = 0.4f; // Толщина корабля (радиус проверки)

    private float moveSpeed => PlayerData.Instance.moveSpeed; // ссылко на значение из данных игрока
    private bool isPathClear = true;

    void Update()
    {
        CheckPath();

        if (isPathClear)
        {
            // Летим вперёд
            Move();
        }
    }

    void Move()
    {
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime); // двигаем кораблик
        background.transform.Translate(moveDirection * moveSpeed * (1 - background_speed) * Time.deltaTime); // предвигаем задник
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