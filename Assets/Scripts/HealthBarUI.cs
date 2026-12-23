using UnityEngine;

public class HealthBar : MonoBehaviour
{
    public Transform fill;

    void Awake()
    {
        SetHealth(1, 1); // starts full
    }

    public void SetHealth(int current, int max)
    {
        float amount = Mathf.Clamp01((float)current / max);
        fill.localScale = new Vector3(amount, 1f, 1f);
        fill.localPosition = new Vector3((amount - 1f) / 2f, 0f, 0f); 
    }
}