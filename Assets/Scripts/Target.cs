using System.Collections;
using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private TargetSpawnZone _zone;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Collider2D _collider;
    [SerializeField] private float _respawnDelay = 1f;

    private Coroutine _respawnRoutine;
    private WaitForSeconds _respawnWait;

    private void Awake()
    {
        _respawnWait = new WaitForSeconds(_respawnDelay);
    }

    public void Show()
    {
        StopRespawn();
        transform.position = _zone.GetRandomPoint();
        SetVisible(true);
    }

    public void Hit()
    {
        StopRespawn();
        SetVisible(false);
        _respawnRoutine = StartCoroutine(RespawnAfterDelay());
    }

    public void Hide()
    {
        StopRespawn();
        SetVisible(false);
    }

    private IEnumerator RespawnAfterDelay()
    {
        yield return _respawnWait;

        _respawnRoutine = null;
        Show();
    }

    private void StopRespawn()
    {
        if (_respawnRoutine == null)
        {
            return;
        }

        StopCoroutine(_respawnRoutine);
        _respawnRoutine = null;
    }

    private void SetVisible(bool isVisible)
    {
        _spriteRenderer.enabled = isVisible;
        _collider.enabled = isVisible;
    }
}