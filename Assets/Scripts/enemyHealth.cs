using Abertay.Analytics;
using System.Collections.Generic;
using UnityEngine;

public class enemyHealth : MonoBehaviour

{
    private int maxHealth;
    public HealthBar healthBar;
    public AudioClip deathSound;
    public int health = 30;
    private bool isDead;

    void Awake()
    {
        maxHealth = health;
    }


    [Range(0f, 1f)] public float volume = 0.5f;

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        health -= amount;
        if (healthBar != null) healthBar.SetHealth(health, maxHealth);
        if (health <= 0)
        {
            isDead = true;
            if (deathSound != null)
                ScoreManager.instance.AddPoints(50);
            AudioSource.PlayClipAtPoint(deathSound, Camera.main.transform.position, volume);
            AnalyticsManager.SendCustomEvent("EnemyKilled", new Dictionary<string, object>());
            Destroy(gameObject);
        }
    }
}
