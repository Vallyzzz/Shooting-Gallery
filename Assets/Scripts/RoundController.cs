using UnityEngine;

public class RoundController : MonoBehaviour
{
    [SerializeField] private float _roundDuration = 30f;
    [SerializeField] private GameObject _hudPanel;
    [SerializeField] private ScoreCounter _score;
    [SerializeField] private ResultsView _resultsView;
    [SerializeField] private AmmoMagazine _magazine;
    [SerializeField] private Target[] _targets;

    private float _timeLeft;

    public bool IsRunning { get; private set; }

    public float TimeLeftNormalized => _timeLeft / _roundDuration;

    private void Start()
    {
        _hudPanel.SetActive(false);
        HideTargets();
    }

    private void Update()
    {
        if (!IsRunning)
        {
            return;
        }

        _timeLeft -= Time.deltaTime;

        if (_timeLeft <= 0f)
        {
            FinishRound();
        }
    }

    public void StartRound()
    {
        _timeLeft = _roundDuration;
        _hudPanel.SetActive(true);
        _score.ResetStats();
        _magazine.Refill();
        ShowTargets();
        IsRunning = true;
    }

    private void FinishRound()
    {
        _timeLeft = 0f;
        IsRunning = false;
        _magazine.CancelReload();
        HideTargets();
        _hudPanel.SetActive(false);
        _resultsView.Show(_score.Score, _score.AccuracyPercent);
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