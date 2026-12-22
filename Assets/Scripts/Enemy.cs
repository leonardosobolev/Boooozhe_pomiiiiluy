using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyData data;

    private int currentHealth;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        if (data == null)
        {
            Debug.LogError("EnemyData не підключений до " + gameObject.name);
            return;
        }

        currentHealth = data.health;

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && data.enemySprite != null)
        {
            spriteRenderer.sprite = data.enemySprite;
        }

        gameObject.name = data.enemyName;

        Debug.Log($"Створено ворога: {data.enemyName} | HP: {currentHealth} | Speed: {data.speed}");
    }

    void Update()
    {
        transform.Translate(Vector3.left * data.speed * Time.deltaTime);
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log($"{data.enemyName} отримав {amount} шкоди. Залишилось HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log($"{data.enemyName} знищений!");
        Destroy(gameObject);
    }
}
