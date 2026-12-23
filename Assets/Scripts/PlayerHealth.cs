using Abertay.Analytics;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public int projectileDamage = 5;
    public int enemyDamage = 20;

    public AudioSource music;
    public AudioReverbFilter reverb;
    public HealthBar healthBar;

    private bool isDead;
    public GameObject gameOverPanel; 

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
        if (healthBar != null) healthBar.SetHealth(currentHealth, maxHealth);
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    void Die()
    {
        if (!isDead)
        {
            isDead = true;

            var parameters = new Dictionary<string, object>
    {
        { "SurvivalTime", Time.timeSinceLevelLoad }
    };
            AnalyticsManager.SendCustomEvent("PlayerDeath", parameters);


            Time.timeScale = 0f; 
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
            if (music != null) music.GetComponent<MusicSlowdown>().SlowDown();
            if (reverb != null) reverb.enabled = true;
            gameObject.SetActive(false);
     
        }

    }


    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}