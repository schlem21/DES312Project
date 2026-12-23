using UnityEngine;
using UnityEngine.InputSystem;

public class MenuParallax : MonoBehaviour
{
    public float strength = 30f;
    public float smoothing = 5f;

    private RectTransform rect;
    private Vector2 startPosition;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        startPosition = rect.anchoredPosition;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        Vector2 mouse = Mouse.current.position.ReadValue();
        float x = Mathf.Clamp(mouse.x / Screen.width - 0.5f, -0.5f, 0.5f);
        float y = Mathf.Clamp(mouse.y / Screen.height - 0.5f, -0.5f, 0.5f);

        Vector2 target = startPosition - new Vector2(x, y) * strength * 2f;
        rect.anchoredPosition = Vector2.Lerp(rect.anchoredPosition, target, smoothing * Time.unscaledDeltaTime);
    }
}
