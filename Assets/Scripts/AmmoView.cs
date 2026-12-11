using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AmmoView : MonoBehaviour
{
    [SerializeField] private AmmoMagazine _magazine;
    [SerializeField] private Image _iconPrefab;
    [SerializeField] private Transform _iconsRoot;
    [SerializeField] private GameObject _reloadLabel;

    private readonly List<Image> _icons = new List<Image>();

    private void Awake()
    {
        for (int i = 0; i < _magazine.MagazineSize; i++)
        {
            _icons.Add(Instantiate(_iconPrefab, _iconsRoot));
        }
    }

    private void OnEnable()
    {
        _magazine.AmmoChanged += ShowAmmo;
        _magazine.ReloadStarted += ShowReloadLabel;
        _magazine.ReloadFinished += HideReloadLabel;
        ShowAmmo(_magazine.AmmoCount);
        _reloadLabel.SetActive(_magazine.IsReloading);
    }

    private void OnDisable()
    {
        _magazine.AmmoChanged -= ShowAmmo;
        _magazine.ReloadStarted -= ShowReloadLabel;
        _magazine.ReloadFinished -= HideReloadLabel;
    }

    private void ShowAmmo(int ammoCount)
    {
        for (int i = 0; i < _icons.Count; i++)
        {
            _icons[i].enabled = i < ammoCount;
        }
    }

    private void ShowReloadLabel()
    {
        _reloadLabel.SetActive(true);
    }

    private void HideReloadLabel()
    {
        _reloadLabel.SetActive(false);
    }
}