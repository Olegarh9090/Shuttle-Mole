using UnityEngine;
using System.Collections.Generic;
using GameAudio;

[RequireComponent(typeof(LineRenderer))]
public class ShipLaser : MonoBehaviour
{
    [Header("Настройки луча")]
    public float laserDuration = 0.05f;
    public LayerMask hitMask = ~0;
    private float damage => PlayerData.Instance.result_dron_damage;
    public float reload_duration_set = 2f;
    public float fire_distance = 0f;
    private bool reloading;
    private float reload_duration;
    private Rock current_target = null;

    [Header("Настройки поворота")]
    public float rotationSpeed = 720f;
    public float angle_range = 45f;

    [Header("Режим работы")]
    public bool auto = false;

    private LineRenderer line;
    private Camera mainCam;
    private float hideTimer = 0f;
    private Wallet wallet; // ищем у владельца, в инспекторе не задаём

    private List<Rock> targets =>
        Visor.Instance != null ? Visor.Instance.CurrentTargets : null;

    [SerializeField] private SoundEffect shootSound;

    void Awake()
    {
        reloading = false;
        line = GetComponent<LineRenderer>();
        line.positionCount = 2;
        line.enabled = false;
        mainCam = Camera.main;

        ResolveWallet();
    }


    private void ResolveWallet()
    {
        wallet = GetComponentInParent<Wallet>();
    }

    void Update()
    {
        if (auto)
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
            if (line.enabled == false) AimAtMouse();
            if (Input.GetMouseButtonDown(0))
            {
                if (Shout_is_available()) FireLaser();
            }
        }

        timers();
    }

    private bool Shout_is_available()
    {
        return reloading == false && IsTargetInRange(current_target, fire_distance) && Energy_is_enought();
    }

    private bool Energy_is_enought()
    {
        return PlayerData.Instance.current_energy > 0;
    }

    private bool IsTargetInRange(Rock target, float range)
    {
        if (range == 0) return true;
        if (target == null) return false;
        Vector2 myPos = transform.position;
        Vector2 targetPos = target.transform.position;
        float dx = targetPos.x - myPos.x;
        float dy = targetPos.y - myPos.y;
        return (dx * dx + dy * dy) <= range * range;
    }

    private Rock GetNearestTarget()
    {
        var list = targets;
        if (list == null || list.Count == 0) return null;

        Vector2 myPos = transform.position;
        Rock nearest = null;
        float bestSqrDist = float.MaxValue;

        for (int i = 0; i < list.Count; i++)
        {
            Rock rock = list[i];
            if (rock == null) continue;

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
        if (line.enabled)
        {
            hideTimer -= Time.deltaTime;
            if (hideTimer <= 0f)
                line.enabled = false;
        }

        if (reload_duration > 0)
        {
            reload_duration -= Time.deltaTime;
        }
        else { reloading = false; }
    }

    private void AimAtMouse()
    {
        Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
        AimAtTarget(mouseWorld);
    }

    private void AimAtTarget(Vector3 targetPos)
    {
        Vector3 direction = targetPos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        if (angle > angle_range && angle > 0) angle = angle_range;
        else if (angle < -angle_range) angle = -angle_range;

        Quaternion targetRot = Quaternion.Euler(0f, 0f, angle);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }

    private void FireLaser()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound(shootSound);

        Vector3 origin = transform.position;
        Vector3 direction = transform.right;
        RaycastHit2D hit2D = Physics2D.Raycast(origin, direction, fire_distance > 0f ? fire_distance : 100f, hitMask);
        Vector3 endPoint;

        if (hit2D.collider != null)
        {
            endPoint = hit2D.point;
            Rock ore = hit2D.collider.GetComponent<Rock>();
            if (ore != null)
            {
                ore.TakeDamage(damage, wallet);
            }
        }
        else
        {
            endPoint = origin + direction * (fire_distance > 0f ? fire_distance : 100f);
        }

        line.SetPosition(0, origin);
        line.SetPosition(1, endPoint);
        line.enabled = true;
        hideTimer = laserDuration;
        PlayerData.Instance.Consume_energy();
        reloading = true;
        reload_duration = reload_duration_set;
    }

}