using UnityEngine;

public class RoundController : MonoBehaviour
{
    [SerializeField] private GameObject _hudPanel;
    [SerializeField] private Target[] _targets;
    [SerializeField] private ScoreCounter _score;

    public bool IsRunning { get; private set; }

    private void Start()
    {
        _hudPanel.SetActive(false);
        HideTargets();
    }

    public void StartRound()
    {
        _hudPanel.SetActive(true);
        _score.ResetStats();
        ShowTargets();
        IsRunning = true;
    }

    private void ShowTargets()
    {
        foreach (Target target in _targets)
        {
            target.Show();
        }
    }

    private void HideTargets()
    {
        foreach (Target target in _targets)
        {
            target.Hide();
        }
    }
}