using UnityEngine;
using UnityEngine.UI;

public class ButtonClickSound : MonoBehaviour
{
    [SerializeField] private Canvas _canvas;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _clickClip;

    private Button[] _buttons;

    private void Awake()
    {
        _audioSource.ignoreListenerPause = true;
        _buttons = _canvas.GetComponentsInChildren<Button>(true);
    }

    private void OnEnable()
    {
        foreach (Button button in _buttons)
        {
            button.onClick.AddListener(PlayClick);
        }
    }

    private void OnDisable()
    {
        foreach (Button button in _buttons)
        {
            button.onClick.RemoveListener(PlayClick);
        }
    }

    private void PlayClick()
    {
        _audioSource.PlayOneShot(_clickClip);
    }
}