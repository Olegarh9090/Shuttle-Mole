using UnityEngine;
using System.Collections;

public class Rock : MonoBehaviour
{
    [Header("Здоровье")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Эффект при уроне")]
    public Color hitColor = new Color(1f, 0.3f, 0.3f, 1f); // красноватая вспышка
    public float flashDuration = 0.08f;  // длительность вспышки

    private SpriteRenderer sr;
    private Color originalColor;
    private Coroutine flashRoutine;

    void Start()
    {
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
    }

    public void TakeDamage(float damage, Wallet wallet)
    {
        currentHealth -= damage;

        // Запускаем/перезапускаем вспышку
        if (sr != null)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(Flash());
        }

        if (currentHealth <= 0f) Die(wallet);
    }

    IEnumerator Flash() // функция изменения цвета при добыче
    {
        sr.color = hitColor;
        yield return new WaitForSeconds(flashDuration);
        sr.color = originalColor;
        flashRoutine = null;
    }

    void Die(Wallet wallet) // уничтожение обекта
    {
        Harvest(wallet); // добыча в наследниках
        Destroy(gameObject);
    }
    
    protected virtual void Harvest(Wallet wallet){} // для наследников
}