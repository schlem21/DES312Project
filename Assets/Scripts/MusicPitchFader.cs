using System.Collections;
using UnityEngine;

public class MusicSlowdown : MonoBehaviour
{
    public float targetPitch = 0.75f;
    public float duration = 1f;

    public void SlowDown()
    {
        StartCoroutine(Fade());
    }

    IEnumerator Fade()
    {
        AudioSource music = GetComponent<AudioSource>();
        float startPitch = music.pitch;

        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            music.pitch = Mathf.Lerp(startPitch, targetPitch, t / duration);
            yield return null;
        }

        music.pitch = targetPitch;
    }
}
