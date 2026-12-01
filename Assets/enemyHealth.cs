using UnityEngine;

public class enemyHealth : MonoBehaviour

{
    public int health = 30;

    public void TakeDamage(int amount)
    {
        health -= amount;
        Debug.Log(name + " took " + amount + ", health now " + health);
        if (health <= 0) Destroy(gameObject);
    }
}
