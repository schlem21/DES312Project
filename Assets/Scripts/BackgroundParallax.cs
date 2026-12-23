using UnityEngine;

public class Parallax : MonoBehaviour
{
    public Transform player;
    public float strengthX = 0.1f;
    public float strengthY = 0.05f;

    private Vector3 startPosition;
    private Vector3 playerStart;

    void Start()
    {
        startPosition = transform.position;
        playerStart = player.position;
    }

    void LateUpdate()
    {
        Vector3 moved = player.position - playerStart;
        Vector3 offset = new Vector3(moved.x * strengthX, moved.y * strengthY, 0f);
        transform.position = startPosition - offset;
    }
}