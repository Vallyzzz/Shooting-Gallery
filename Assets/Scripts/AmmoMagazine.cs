using System;
using System.Collections;
using UnityEngine;

public class AmmoMagazine : MonoBehaviour
{
    [SerializeField] private int _magazineSize = 6;
    [SerializeField] private float _reloadDuration = 1f;

    private int _ammoCount;
    private Coroutine _reloadRoutine;
    private WaitForSeconds _reloadWait;

    public event Action<int> AmmoChanged;
    public event Action ReloadStarted;
    public event Action ReloadFinished;

    public int MagazineSize => _magazineSize;
    public int AmmoCount => _ammoCount;
    public bool IsReloading => _reloadRoutine != null;

    private void Awake()
    {
        _reloadWait = new WaitForSeconds(_reloadDuration);
    }

    public void Refill()
    {
        CancelReload();
        _ammoCount = _magazineSize;
        AmmoChanged?.Invoke(_ammoCount);
    }

    public bool TryConsume()
    {
        if (IsReloading || _ammoCount <= 0)
        {
            return false;
        }

        _ammoCount--;
        AmmoChanged?.Invoke(_ammoCount);
        return true;
    }

    public void StartReload()
    {
        if (IsReloading)
        {
            return;
        }

        _reloadRoutine = StartCoroutine(Reload());
    }

    public void CancelReload()
    {
        if (_reloadRoutine == null)
        {
            return;
        }

        StopCoroutine(_reloadRoutine);
        _reloadRoutine = null;
        ReloadFinished?.Invoke();
    }

    private IEnumerator Reload()
    {
        ReloadStarted?.Invoke();

        yield return _reloadWait;

        _ammoCount = _magazineSize;
        _reloadRoutine = null;
        AmmoChanged?.Invoke(_ammoCount);
        ReloadFinished?.Invoke();
    }
}