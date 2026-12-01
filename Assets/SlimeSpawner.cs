using UnityEngine;

public class SlimeSpawner : MonoBehaviour
{
    public GameObject slimePrefab;  
    public Transform player;
    public float spawnInterval = 5f;
    public Vector2 spawnPointA = new Vector2(-8f, -4f);
    public Vector2 spawnPointB = new Vector2(8f, 4f);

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
        Vector2 pos = Random.value < 0.5f ? spawnPointA : spawnPointB;
        GameObject slime = Instantiate(slimePrefab, pos, Quaternion.identity);

        if (slime.TryGetComponent(out projectilespawning shooter))
        {
            shooter.player = player;
        }

    }
}