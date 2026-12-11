using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Shooter : MonoBehaviour
{
    private const int LeftMouseButton = 0;

    [SerializeField] private Camera _mainCamera;
    [SerializeField] private LayerMask _targetMask;
    [SerializeField] private float _maxShotDistance = 100f;
    [SerializeField] private KeyCode _reloadKey = KeyCode.R;
    [SerializeField] private RoundController _round;
    [SerializeField] private ScoreCounter _score;
    [SerializeField] private PauseController _pause;
    [SerializeField] private AmmoMagazine _magazine;
    [SerializeField] private Button _reloadButton;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip[] _hitClips;
    [SerializeField] private AudioClip _missClip;

    private void OnEnable()
    {
        _reloadButton.onClick.AddListener(StartReload);
    }

    private void OnDisable()
    {
        _reloadButton.onClick.RemoveListener(StartReload);
    }

    private void Update()
    {
        if (!CanPlay())
        {
            return;
        }

        if (Input.GetKeyDown(_reloadKey))
        {
            StartReload();
        }

        if (Input.GetMouseButtonDown(LeftMouseButton))
        {
            Shoot();
        }
    }

    private bool CanPlay()
    {
        return _round.IsRunning && !_pause.IsPaused;
    }

    private void StartReload()
    {
        if (!CanPlay())
        {
            return;
        }

        _magazine.StartReload();
    }

    private void Shoot()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (!_magazine.TryConsume())
        {
            return;
        }

        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, _maxShotDistance, _targetMask);
        Target target = hit.collider != null ? hit.collider.GetComponent<Target>() : null;
        bool isHit = target != null;

        if (isHit)
        {
            target.Hit();
        }

        _score.RegisterShot(isHit);
        PlayShotSound(isHit);
    }

    private void PlayShotSound(bool isHit)
    {
        AudioClip clip = isHit ? _hitClips[Random.Range(0, _hitClips.Length)] : _missClip;
        _audioSource.PlayOneShot(clip);
    }
}