using Abertay.Analytics;
using System.Collections.Generic;
using UnityEngine;

public class ReflectAction : MonoBehaviour
{
    public KeyCode parryKey = KeyCode.Space;
    public float parryDuration = 0.3f;
    public AudioClip deflectSound;
    public AudioSource audioSource;
    [Range(0f, 1f)] public float volume = 0.5f;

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
    private void OnTriggerStay2D(Collider2D deflection)
    {
        if (!parryActive) return;
        if (!deflection.CompareTag("Projectile")) return;

        projectile p = deflection.GetComponentInParent<projectile>();

        if (p != null && !p.reflected)
        {
            p.Reflect();

            AnalyticsManager.SendCustomEvent("ProjectileDeflected", new Dictionary<string, object>());
            ScoreManager.instance.AddPoints(p.deflectPoints);

            if (audioSource != null && deflectSound != null)
                audioSource.PlayOneShot(deflectSound, volume);
        }
    }
}
