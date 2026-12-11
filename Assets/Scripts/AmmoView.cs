using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AmmoView : MonoBehaviour
{
    [SerializeField] private AmmoMagazine _magazine;
    [SerializeField] private Image _iconPrefab;
    [SerializeField] private Transform _iconsRoot;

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
        ShowAmmo(_magazine.AmmoCount);
    }

    private void OnDisable()
    {
        _magazine.AmmoChanged -= ShowAmmo;
    }

    private void ShowAmmo(int ammoCount)
    {
        for (int i = 0; i < _icons.Count; i++)
        {
            _icons[i].enabled = i < ammoCount;
        }
    }
}