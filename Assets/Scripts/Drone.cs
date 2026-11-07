using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Wallet))]
public class Drone : MonoBehaviour
{
    [Header("Движение")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 360f;
    public float stopDistance = 2f;

    [Header("Сдача денег")]
    public Transform playerShip;
    public float deliveryDistance = 2f;
    public float flyToPlayerSpeed = 6f;

    private Wallet wallet;
    private Rock currentTarget;

    private List<Rock> targets =>
        Visor.Instance != null ? Visor.Instance.CurrentTargets : null;

    void Awake()
    {
        wallet = GetComponent<Wallet>();
    }

    void Update()
    {
        if (wallet != null && wallet.isFull && playerShip != null)
        {
            FlyToPlayerAndDeliver();
        }
        else
        {
            FlyToNearestRock();
        }
    }

    // --- Режим 1: летим к игроку и сдаём ---
    private void FlyToPlayerAndDeliver()
    {
        Vector2 myPos = transform.position;
        Vector2 playerPos = playerShip.position;
        float distance = Vector2.Distance(myPos, playerPos);

        if (distance <= deliveryDistance)
        {
            Deliver();
            return;
        }

        // Доворот к игроку
        RotateTowards(playerPos);

        // Полёт к игроку
        transform.position = Vector2.MoveTowards(myPos, playerPos, flyToPlayerSpeed * Time.deltaTime);
    }

    // --- Режим 2: летим к ближайшей скале ---
    private void FlyToNearestRock()
    {
        if (Visor.Instance == null) return;

        currentTarget = GetNearestTarget();
        if (currentTarget == null) return;

        Vector2 myPos = transform.position;
        Vector2 targetPos = currentTarget.transform.position;
        float distance = Vector2.Distance(myPos, targetPos);

        if (distance > stopDistance)
        {
            RotateTowards(targetPos);
            transform.position = Vector2.MoveTowards(myPos, targetPos, moveSpeed * Time.deltaTime);
        }
        else
        {
            // Долетели до скалы — можно добывать (если нужно)
            RotateTowards(targetPos); // держим нос к скале, чтобы лазер смотрел на неё
        }
    }

    // --- Общий поворот: один и тот же угол для обоих режимов ---
    private void RotateTowards(Vector2 targetPos)
    {
        Vector2 toTarget = targetPos - (Vector2)transform.position;
        if (toTarget.sqrMagnitude < 0.0001f) return;

        float angle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;
        // Если спрайт смотрит вверх — добавьте -90f здесь, ОДИН раз для всех режимов:
        // float angle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg - 90f;

        Quaternion targetRot = Quaternion.Euler(0f, 0f, angle);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }

    // --- Сдача ---
    private void Deliver()
    {
        if (PlayerData.Instance == null)
        {
            Debug.LogError("PlayerData.Instance == null");
            return;
        }
        if (PlayerData.Instance.wallet == null)
        {
            Debug.LogError("PlayerData.Instance.wallet == null");
            return;
        }

        long amount = wallet.TakeAll();
        if (amount > 0)
        {
            PlayerData.Instance.wallet.AddMoney(amount);
            Debug.Log($"Дрон сдал {amount}, у игрока {PlayerData.Instance.wallet.money}");
        }
    }

    // --- Поиск ближайшей цели ---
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
}