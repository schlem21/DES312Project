using NUnit.Framework.Internal;
using UnityEngine;

public class projectilespawning : MonoBehaviour

{
    public GameObject projectilePrefab;
    public Transform player;
    public float fireInterval = 1f;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= fireInterval)
        {
            timer = 0f;
            Shoot();
        }
    }

    void Shoot()
    {
        Vector2 dir = (player.position - transform.position).normalized;
        GameObject p = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        p.GetComponent<projectile>().direction = dir;
    }

}


