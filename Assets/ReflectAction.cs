using UnityEngine;

public class ReflectAction : MonoBehaviour
{
    public KeyCode parryKey = KeyCode.Space;
    public float parryDuration = 0.3f;

    private bool parryActive = false;
    private float parryTimer = 0f;


    void Start() { Debug.Log("ReflectAction running on " + name); }

    private void Update()
    {
        if (Input.GetKeyDown(parryKey))
        {
            parryActive = true;
            parryTimer = parryDuration;
        }

        if (parryActive)
        {
            parryTimer -= Time.deltaTime;
            if (parryTimer <= 0f)
            {
                parryActive = false;
            }
        }
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (!parryActive) return;

        Debug.Log("Parry active, in zone: " + other.name + " tag = " + other.tag);

        if (!other.CompareTag("Projectile")) return;

        projectile p = other.GetComponentInParent<projectile>();
        Debug.Log("Found projectile script: " + (p != null) + (p != null ? ", reflected = " + p.reflected : ""));

        if (p != null && !p.reflected)
        {
            p.Reflect();
            Debug.Log("Reflected: " + other.name);
        }
    }
}
