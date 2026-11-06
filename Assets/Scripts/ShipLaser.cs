using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
public class ShipLaser : MonoBehaviour
{
    [Header("Настройки луча")]
    public float rayLength = 15f;    // максимальная длина луча (Посути ручная дальность)
    public float laserDuration = 0.05f; // сколько луч виден после выстрела
    public LayerMask hitMask = ~0;      // по каким слоям бьёт (по умолчанию всё)
    public float damage = 10f;
    public float reload_duration_set = 2f;
    public float fire_distance = 0f; // дистанция стрельбы (при 0 не учитывается)
    private bool reloading;
    private float reload_duration;
    private Rock current_target = null;

    [Header("Настройки поворота")]
    public float rotationSpeed = 720f;  // скорость поворота дула к мышке
    public float angle_range = 45f; //диапозон поворота луча

    [Header("Режим работы")]
    public bool auto = false;


    private LineRenderer line;
    private Camera mainCam;
    private float hideTimer = 0f;
    private List<Rock> targets => Visor.Instance.CurrentTargets;

    void Awake()
    {
        reloading = false;
        line = GetComponent<LineRenderer>();
        line.positionCount = 2;
        line.enabled = false; // изначально луч скрыт
        mainCam = Camera.main;
    }

    void Update()
    {

        if(auto) // Если включен авто режим
        {
            current_target = GetNearestTarget();
            if (current_target != null)
            {
                AimAtTarget(current_target.transform.position);
                if (Shout_is_available()) FireLaser();
            }
        }
        else
        {
            // Ручной режим
            if(line.enabled == false) AimAtMouse(); // чисто чтобы луч не двигался пока стрелял
            if (Input.GetMouseButtonDown(0)) // левая кнопка мыши - стрелять
            {
                if(Shout_is_available()) FireLaser();
            }   
        }

        timers();
    }

    private bool Shout_is_available()
    {
        return reloading == false && IsTargetInRange(current_target, fire_distance);
    }

    private bool IsTargetInRange(Rock target, float range) // Проверка что оружие дотягивается до цели
    {
        if (range == 0) return true;
        if (target == null) return false;
        Vector2 myPos = transform.position;
        Vector2 targetPos = target.transform.position;
        float dx = targetPos.x - myPos.x;
        float dy = targetPos.y - myPos.y;
        return (dx * dx + dy * dy) <= range * range;
    }

    private Rock GetNearestTarget() // Функция возвращает ближайшую цель
    {
        var list = targets;
        if (list == null || list.Count == 0) return null;

        Vector2 myPos = transform.position;
        Rock nearest = null;
        float bestSqrDist = float.MaxValue;

        for (int i = 0; i < list.Count; i++)
        {
            Rock rock = list[i];
            if (rock == null) continue; // объект мог быть уничтожен

            Vector2 rockPos = rock.transform.position;
            float dx = rockPos.x - myPos.x;
            float dy = rockPos.y - myPos.y;
            float sqrDist = dx * dx + dy * dy;

            if (sqrDist < bestSqrDist)
            {
                bestSqrDist = sqrDist;
                nearest = rock;
            }
        }
        return nearest;
    }

    private void timers()
    {
        // отключение луча по таймеру
        if (line.enabled)
        {
            hideTimer -= Time.deltaTime;
            if (hideTimer <= 0f)
                line.enabled = false;
        }

        // перезарядка
        if (reload_duration > 0)
        {
            reload_duration -= Time.deltaTime;
        }
        else {reloading = false;}
    }

    // --- Поворот дула к мышке ---
    private void AimAtMouse()
    {
        Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition); // Получаем позицию мышки
        AimAtTarget(mouseWorld);
    }

    // --- Поворот дула к цели ---
    private void AimAtTarget(Vector3 targetPos)
    {
        Vector3 direction = targetPos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Ограничение угла
        if (angle > angle_range && angle > 0) angle = angle_range;
        else if (angle < -angle_range) angle = -angle_range;

        Quaternion targetRot = Quaternion.Euler(0f, 0f, angle);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }

    // --- Выстрел лучом ---
    private void FireLaser()
    {
        Vector3 origin = transform.position;
        Vector3 direction = transform.right;
        RaycastHit2D hit2D = Physics2D.Raycast(origin, direction, rayLength, hitMask);
        Vector3 endPoint;

        if (hit2D.collider != null)
        {
            endPoint = hit2D.point;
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

        reloading = true;
        reload_duration = reload_duration_set;
    }
}