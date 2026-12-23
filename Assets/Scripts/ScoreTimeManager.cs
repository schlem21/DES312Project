using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public TMP_Text timeText;
    public TMP_Text scoreText;
    private int bonusPoints;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        float time = Time.timeSinceLevelLoad;
        int score = bonusPoints + Mathf.FloorToInt(time * 10f);

        timeText.text = $"Time: {Mathf.FloorToInt(time / 60f):00}:{Mathf.FloorToInt(time % 60f):00}";
        scoreText.text = $"Score: {score}";
    }

    public void AddPoints(int points)
    {
        bonusPoints += points;
    }
}