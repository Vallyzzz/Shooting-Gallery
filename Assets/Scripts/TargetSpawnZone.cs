using UnityEngine;

public class TargetSpawnZone : MonoBehaviour
{
    private const float HalfFactor = 0.5f;

    [SerializeField] private Vector2 _size = new Vector2(10f, 4f);
    [SerializeField] private Color _gizmoColor = Color.green;

    public Vector2 GetRandomPoint()
    {
        Vector2 center = transform.position;
        Vector2 halfSize = _size * HalfFactor;

        return new Vector2(
            center.x + Random.Range(-halfSize.x, halfSize.x),
            center.y + Random.Range(-halfSize.y, halfSize.y));
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = _gizmoColor;
        Gizmos.DrawWireCube(transform.position, _size);
    }
}