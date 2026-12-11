using TMPro;
using UnityEngine;

public class ScoreView : MonoBehaviour
{
    private const string ScoreFormat = "Счёт: {0}";

    [SerializeField] private ScoreCounter _score;
    [SerializeField] private TMP_Text _scoreLabel;

    private void OnEnable()
    {
        _score.ScoreChanged += ShowScore;
        ShowScore(_score.Score);
    }

    private void OnDisable()
    {
        _score.ScoreChanged -= ShowScore;
    }

    private void ShowScore(int score)
    {
        _scoreLabel.text = string.Format(ScoreFormat, score);
    }
}