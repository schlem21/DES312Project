using UnityEngine;

public class projectile : MonoBehaviour
{
    public Vector2 direction;
    public float speed = 8f;
    public int damage = 10;
    public bool reflected = false;
    public AudioClip spawnSound;
    public int deflectPoints = 5;
    [Range(0f, 1f)] public float volume = 0.5f;

    void Start()
    {
        Destroy(gameObject, 3f);

        if (spawnSound != null)
            AudioSource.PlayClipAtPoint(spawnSound, Camera.main.transform.position, volume);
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