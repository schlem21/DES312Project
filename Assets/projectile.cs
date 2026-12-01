using UnityEngine;

public class projectile : MonoBehaviour
{
    public Vector2 direction;
    public float speed = 8f;
    public int damage = 10;
    public bool reflected = false;


    void Start()
    {
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    public void Reflect()
    {

        if (reflected) return;
        reflected = true;
        direction = -direction;

    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if (!reflected) return;

        enemyHealth enemy = other.GetComponentInParent<enemyHealth>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
 
}