using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    public int maxHealth = 50;
    private int currentHealth;

    public Slider healthBar;

    [Header("Настройки дистанции")]
    public float activationDistance = 15f;
    private Transform player;

    void Start()
    {
        currentHealth = maxHealth;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        if (healthBar != null)
        {
            healthBar.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("ВНИМАНИЕ: Ты не перетащил полоску в поле Health Bar на боссе " + gameObject.name);
        }
    }

    void Update()
    {
        if (player == null || healthBar == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= activationDistance)
        {
            if (!healthBar.gameObject.activeSelf)
            {
                healthBar.gameObject.SetActive(true);
                healthBar.maxValue = maxHealth;
                healthBar.value = currentHealth;
            }
        }
        else
        {
            if (healthBar.gameObject.activeSelf && healthBar.maxValue == maxHealth)
            {
                healthBar.gameObject.SetActive(false);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (healthBar != null && healthBar.gameObject.activeSelf)
        {
            healthBar.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (SoundManager.instance != null && SoundManager.instance.enemyDeathSound != null)
        {
            SoundManager.instance.PlaySFX(SoundManager.instance.enemyDeathSound);
        }

        if (healthBar != null)
        {
            healthBar.gameObject.SetActive(false);
        }

        Destroy(gameObject);
    }
}