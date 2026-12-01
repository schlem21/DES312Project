using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public int projectileDamage = 5;
    public int enemyDamage = 20;

    public GameObject gameOverPanel; // need to assign a UI panel in inspector

    void Start()
    {
        currentHealth = maxHealth;
        Time.timeScale = 1f; 
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    void OnCollisionEnter2D(Collision2D collision) { HandleHit(collision.gameObject); }
    void OnTriggerEnter2D(Collider2D other) { HandleHit(other.gameObject); }

    void HandleHit(GameObject other)
    {
        if (other.CompareTag("Projectile")) TakeDamage(projectileDamage);
        else if (other.CompareTag("Enemy")) TakeDamage(enemyDamage);
    }

    void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    void Die()
    {
        Time.timeScale = 0f; 
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        gameObject.SetActive(false); 
    }

    // still need to hook this up to a restart button, "OnClick"
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}