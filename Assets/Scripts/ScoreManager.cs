
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    private int totalScore = 0;

    void Start()
    {
        UpdateScore();
    }

    public void AddPoints(int points)
    {
        totalScore += points;
        UpdateScore();

        Debug.Log("Puntos obtenidos: " + points);
        Debug.Log("Puntuacion total: " + totalScore);
    }

    private void UpdateScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "Puntos: " + totalScore;
        }
    }
}
