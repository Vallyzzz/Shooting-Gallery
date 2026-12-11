using System;
using UnityEngine;

public class AmmoMagazine : MonoBehaviour
{
    [SerializeField] private int _magazineSize = 6;

    private int _ammoCount;

    public event Action<int> AmmoChanged;

    public int MagazineSize => _magazineSize;
    public int AmmoCount => _ammoCount;

    public void Refill()
    {
        _ammoCount = _magazineSize;
        AmmoChanged?.Invoke(_ammoCount);
    }

    public bool TryConsume()
    {
        if (_ammoCount <= 0)
        {
            return false;
        }

        _ammoCount--;
        AmmoChanged?.Invoke(_ammoCount);
        return true;
    }
}