using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Attach to a transparent UI Image covering the right-side look region.</summary>
public sealed class MobileLookPad : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    [SerializeField] private MobileFPSController player;
    [SerializeField] private float sensitivity = 1f;

    private Vector2 previousPosition;
    private bool tracking;

    public void OnPointerDown(PointerEventData eventData)
    {
        previousPosition = eventData.position;
        tracking = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!tracking || player == null)
            return;

        Vector2 delta = (eventData.position - previousPosition) * sensitivity;
        previousPosition = eventData.position;
        player.AddLookDelta(delta);
    }

    private void OnDisable()
    {
        tracking = false;
    }
}
