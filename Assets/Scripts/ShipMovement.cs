using System.Diagnostics;
using System.Security;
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
    public float xSize = 1f; // Толщина корабля (радиус проверки)
    public float ySize = 1f;
    public float end_of_level = 200f;

    private float moveSpeed => PlayerData.Instance.moveSpeed; // ссылко на значение из данных игрока
    private bool isPathClear = true;
    
    void Start()
    {
        PlayerData.Instance.current_energy = PlayerData.Instance.result_max_energy;
    }
    
    
    void Update()
    {
        if(transform.position.x > end_of_level || PlayerData.Instance.current_energy <= 0)
        {
                SceneLoader.Instance.GoToScene("Menu");
        }
        CheckPath();

        if (isPathClear)
        {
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
        // // Бросаем "толстый" луч (CircleCast) вперёд, чтобы учесть габариты корабля
        // RaycastHit2D hit = Physics2D.CircleCast(
        //     transform.position,
        //     checkRadius,
        //     moveDirection,
        //     checkDistance,
        //     obstacleMask
        // );



        // Бросаем "толстый" луч (BoxCast) вперёд, чтобы учесть габариты корабля
        RaycastHit2D hit = Physics2D.BoxCast(
            transform.position,      // origin: центр коробки
            new Vector2(xSize, ySize),               // size: размер коробки (Vector2)
            0f,                      // angle: угол поворота коробки (0 = без поворота)
            moveDirection,           // direction: направление броска
            checkDistance,           // distance: максимальная дистанция
            obstacleMask             // layerMask: слои препятствий
        );

        // Если луч кого-то нашел — путь занят
        isPathClear = (hit.collider == null);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = isPathClear ? Color.green : Color.red;
        
        Vector3 start = transform.position;
        Vector3 end = start + (Vector3)(moveDirection.normalized * checkDistance);
        Vector2 size = new Vector2(xSize, ySize);
        
        // Рисуем направляющую линию
        Gizmos.DrawLine(start, end);
        DrawWireRect(end, size);
    }

    // Вспомогательный метод для отрисовки 2D-прямоугольника через Gizmos
    private void DrawWireRect(Vector3 center, Vector2 size)
    {
        float halfW = size.x * 0.5f;
        float halfH = size.y * 0.5f;
        
        Vector3[] corners = new Vector3[4];
        corners[0] = center + new Vector3(-halfW, -halfH, 0f);
        corners[1] = center + new Vector3( halfW, -halfH, 0f);
        corners[2] = center + new Vector3( halfW,  halfH, 0f);
        corners[3] = center + new Vector3(-halfW,  halfH, 0f);
        
        for (int i = 0; i < 4; i++)
        {
            Gizmos.DrawLine(corners[i], corners[(i + 1) % 4]);
        }
    }
}