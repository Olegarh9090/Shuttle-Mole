using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class ShipLaser : MonoBehaviour
{
    [Header("Настройки луча")]
    public float maxDistance = 100f;       // максимальная длина луча
    public float laserDuration = 0.05f;    // сколько луч виден после выстрела
    public LayerMask hitMask = ~0;         // по каким слоям бьёт (по умолчанию всё)

    [Header("Настройки поворота")]
    public float rotationSpeed = 720f;     // скорость поворота дула к мышке
    public float angle_range = 45f; //диапозон поворота луча

    [Header("Настройки игровые")]
    public float damage = 10f;

    private LineRenderer line;
    private Camera mainCam;
    private float hideTimer = 0f;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = 2;
        line.enabled = false; // изначально луч скрыт
        mainCam = Camera.main;
    }

    void Update()
    {
        if(line.enabled == false) AimAtMouse(); // чисто чтобы луч не двигался пока стрелял

        if (Input.GetMouseButtonDown(0)) // левая кнопка мыши - стрелять
        {
            FireLaser();
        }

        // отключение луча по таймеру
        if (line.enabled)
        {
            hideTimer -= Time.deltaTime;
            if (hideTimer <= 0f)
                line.enabled = false;
        }
    }

    // --- Поворот дула к мышке ---
    void AimAtMouse()
    {
        Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition); // Получаем позицию мышки
        Vector3 direction = mouseWorld - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Debug.Log(angle);
        if(angle > angle_range & angle > 0) angle = angle_range;
        else if(angle < -angle_range) angle = -angle_range;
        Quaternion targetRot = Quaternion.Euler(0f, 0f, angle);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }

    // --- Выстрел лучом ---
    void FireLaser()
    {
        Vector3 origin = transform.position;
        Vector3 direction = transform.right;
        float rayLength = 1000f;

        RaycastHit2D hit2D = Physics2D.Raycast(origin, direction, rayLength, hitMask);
        Vector3 endPoint;

        if (hit2D.collider != null)
        {
            endPoint = hit2D.point;

            // Наносим урон, если у объекта есть компонент OreRock
            Rock ore = hit2D.collider.GetComponent<Rock>();
            if (ore != null)
            {
                ore.TakeDamage(damage); // урон за один выстрел
            }
        }
        else
        {
            // Ни во что не попали — луч летит «в бесконечность»
            endPoint = origin + direction * rayLength;
        }

        line.SetPosition(0, origin);
        line.SetPosition(1, endPoint);
        line.enabled = true;
        hideTimer = laserDuration;
    }
}