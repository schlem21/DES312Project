using UnityEngine;

public class ReflectAction : MonoBehaviour
{
    public KeyCode parryKey = KeyCode.Space;
    public float parryDuration = 0.3f;

    private bool parryActive = false;
    private float parryTimer = 0f;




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



        if (!other.CompareTag("Projectile")) return;

        projectile p = other.GetComponentInParent<projectile>();


        if (p != null && !p.reflected)
        {
            p.Reflect();

        }
    }
}
