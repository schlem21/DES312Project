using UnityEngine;

public class enemyHealth : MonoBehaviour

{
    public int health = 30;

    public void TakeDamage(int amount)
    {
        health -= amount;

        if (health <= 0) Destroy(gameObject);
    }
}
