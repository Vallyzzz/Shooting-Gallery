using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    private const string MusicVolumeParameter = "MusicVolume";
    private const string EffectsVolumeParameter = "EffectsVolume";
    private const float DecibelsMultiplier = 20f;

    [SerializeField] private AudioMixer _mixer;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _effectsSlider;

    private void OnEnable()
    {
        _musicSlider.onValueChanged.AddListener(ApplyMusicVolume);
        _effectsSlider.onValueChanged.AddListener(ApplyEffectsVolume);
    }

    private void OnDisable()
    {
        _musicSlider.onValueChanged.RemoveListener(ApplyMusicVolume);
        _effectsSlider.onValueChanged.RemoveListener(ApplyEffectsVolume);
    }

    private void Start()
    {
        ApplyMusicVolume(_musicSlider.value);
        ApplyEffectsVolume(_effectsSlider.value);
    }

    private void ApplyMusicVolume(float value)
    {
        SetVolume(MusicVolumeParameter, value);
    }

    private void ApplyEffectsVolume(float value)
    {
        SetVolume(EffectsVolumeParameter, value);
    }

    private void SetVolume(string parameter, float value)
    {
        _mixer.SetFloat(parameter, Mathf.Log10(value) * DecibelsMultiplier);
    }
}