using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private GameObject _aboutPanel;
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _aboutButton;
    [SerializeField] private Button _settingsBackButton;
    [SerializeField] private Button _aboutBackButton;
    [SerializeField] private RoundController _round;

    private void OnEnable()
    {
        _playButton.onClick.AddListener(StartGame);
        _settingsButton.onClick.AddListener(ShowSettings);
        _aboutButton.onClick.AddListener(ShowAbout);
        _settingsBackButton.onClick.AddListener(HideSettings);
        _aboutBackButton.onClick.AddListener(HideAbout);
    }

    private void OnDisable()
    {
        _playButton.onClick.RemoveListener(StartGame);
        _settingsButton.onClick.RemoveListener(ShowSettings);
        _aboutButton.onClick.RemoveListener(ShowAbout);
        _settingsBackButton.onClick.RemoveListener(HideSettings);
        _aboutBackButton.onClick.RemoveListener(HideAbout);
    }

    private void StartGame()
    {
        _mainMenuPanel.SetActive(false);
        _round.StartRound();
    }

    private void ShowSettings()
    {
        _mainMenuPanel.SetActive(false);
        _settingsPanel.SetActive(true);
    }

    private void HideSettings()
    {
        _settingsPanel.SetActive(false);
        _mainMenuPanel.SetActive(true);
    }

    private void ShowAbout()
    {
        _mainMenuPanel.SetActive(false);
        _aboutPanel.SetActive(true);
    }

    private void HideAbout()
    {
        _aboutPanel.SetActive(false);
        _mainMenuPanel.SetActive(true);
    }
}