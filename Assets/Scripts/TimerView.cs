using UnityEngine;
using UnityEngine.UI;

public class TimerView : MonoBehaviour
{
    [SerializeField] private RoundController _round;
    [SerializeField] private Image _fillImage;

    private void Update()
    {
        _fillImage.fillAmount = _round.TimeLeftNormalized;
    }
}