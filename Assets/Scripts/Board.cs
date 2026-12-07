using UnityEngine;

public sealed class Board : MonoBehaviour
{
    private const float DroppedLifetime = 5f;

    [SerializeField] private Transform nextPosition;

    private bool _isAvailable = true;

    public Vector3 StackPosition => nextPosition != null ? nextPosition.position : transform.position;

    public bool TryCollect()
    {
        if (!_isAvailable)
            return false;

        MakeUnavailable();
        return true;
    }

    public void Store()
    {
        MakeUnavailable();
    }

    public void Drop(Vector3 position)
    {
        MakeUnavailable();
        transform.SetParent(null, true);
        transform.position = position;
        Destroy(gameObject, DroppedLifetime);
    }

    private void MakeUnavailable()
    {
        _isAvailable = false;
        foreach (Collider item in GetComponentsInChildren<Collider>())
            item.enabled = false;
    }
}
