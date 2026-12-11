using TMPro;
using UnityEngine;

public class ResultsView : MonoBehaviour
{
    private const string ScoreFormat = "Очки: {0}";
    private const string AccuracyFormat = "Точность: {0:0}%";

    [SerializeField] private TMP_Text _scoreLabel;
    [SerializeField] private TMP_Text _accuracyLabel;

    public void Show(int score, float accuracyPercent)
    {
        _scoreLabel.text = string.Format(ScoreFormat, score);
        _accuracyLabel.text = string.Format(AccuracyFormat, accuracyPercent);
        gameObject.SetActive(true);
    }
}