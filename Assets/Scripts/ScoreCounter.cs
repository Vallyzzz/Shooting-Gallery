using System;
using UnityEngine;

public class ScoreCounter : MonoBehaviour
{
    private const float PercentMultiplier = 100f;

    [SerializeField] private int _pointsPerHit = 10;

    private int _shotCount;
    private int _hitCount;

    public event Action<int> ScoreChanged;

    public int Score => _hitCount * _pointsPerHit;

    public float AccuracyPercent =>
        _shotCount == 0 ? 0f : (float)_hitCount / _shotCount * PercentMultiplier;

    public void RegisterShot(bool isHit)
    {
        _shotCount++;

        if (isHit)
        {
            _hitCount++;
        }

        ScoreChanged?.Invoke(Score);
    }

    public void ResetStats()
    {
        _shotCount = 0;
        _hitCount = 0;
        ScoreChanged?.Invoke(Score);
    }
}