using UnityEngine;
using static UnityEditor.PlayerSettings;

public class FireballSpawnerALT : MonoBehaviour
{
    public GameObject fireballALTPrefab;
    public Transform player;
    public float spawnInterval = 10f;
    public Vector2 spawnPoint = new Vector2(-7f, 3.5f);
    public Transform patrolA;
    public Transform patrolB;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            Spawn();
        }
    }

    void Spawn()
    {
        GameObject fireball = Instantiate(fireballALTPrefab, spawnPoint, Quaternion.identity);

        if (fireball.TryGetComponent(out projectilespawning shooter))
        {
            shooter.player = player;
        }

        if (fireball.TryGetComponent(out EnemyPatrol patrol))
        {
            patrol.pointA = patrolA;
            patrol.pointB = patrolB;
        }
    }
}