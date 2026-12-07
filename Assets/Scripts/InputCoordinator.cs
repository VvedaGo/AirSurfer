using UnityEngine;
using UnityEngine.EventSystems;

public sealed class InputCoordinator : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    private const float VerticalTravelPerScreen = 14f;

    [SerializeField] private Player _player;

    private int? _pointerId;
    private float _initialY;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_player == null || _pointerId.HasValue || eventData.button != PointerEventData.InputButton.Left)
            return;

        _pointerId = eventData.pointerId;
        _initialY = eventData.position.y;
        _player.BeginFlight();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (_pointerId == eventData.pointerId)
            ClearPointer();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (_player != null && _pointerId == eventData.pointerId)
            _player.SetFlightOffset((eventData.position.y - _initialY) * VerticalTravelPerScreen / Mathf.Max(1, Screen.height));
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused)
            ClearPointer();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            ClearPointer();
    }

    private void OnDisable()
    {
        ClearPointer();
    }

    private void ClearPointer()
    {
        _pointerId = null;
        if (_player != null)
            _player.EndFlight();
    }
}
