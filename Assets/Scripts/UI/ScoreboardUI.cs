using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ScoreboardUI : MonoBehaviour
{
    public static ScoreboardUI Instance;
    public Text scoreText;

    void Awake()
    {
        Instance = this;
    }

    public void UpdateScores(Dictionary<int, int> scores)
    {
        scoreText.text = "";
        foreach (var kv in scores)
        {
            scoreText.text += $"P{kv.Key}: {kv.Value}\n";
        }
    }
}
