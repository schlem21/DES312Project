using UnityEngine;

public class ParryDetector : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Projectile"))
        {
            Debug.Log("Projectile entered parry zone: " + other.name);
            // Put your parry logic here, e.g. Destroy(other.gameObject);
        }
    }
}