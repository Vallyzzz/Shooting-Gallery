using UnityEngine;
using UnityEngine.UI;

public class PauseController : MonoBehaviour
{
    private const float PausedTimeScale = 0f;
    private const float NormalTimeScale = 1f;

    [SerializeField] private Button _pauseButton;
    [SerializeField] private Button _resumeButton;
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private Button _settingsBackButton;

    public bool IsPaused { get; private set; }

    private void OnEnable()
    {
        _pauseButton.onClick.AddListener(Pause);
        _resumeButton.onClick.AddListener(Resume);
    }

    private void OnDisable()
    {
        _pauseButton.onClick.RemoveListener(Pause);
        _resumeButton.onClick.RemoveListener(Resume);
    }

    private void OnDestroy()
    {
        Time.timeScale = NormalTimeScale;
    }

    private void Pause()
    {
        IsPaused = true;
        Time.timeScale = PausedTimeScale;
        _pausePanel.SetActive(true);
        _settingsPanel.SetActive(true);
        _settingsBackButton.gameObject.SetActive(false);
    }

    private void Resume()
    {
        IsPaused = false;
        Time.timeScale = NormalTimeScale;
        _pausePanel.SetActive(false);
        _settingsPanel.SetActive(false);
        _settingsBackButton.gameObject.SetActive(true);
    }
}