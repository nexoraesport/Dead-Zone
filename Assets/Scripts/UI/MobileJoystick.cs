using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Attach to a joystick background UI Image. Assign its handle and player controller.</summary>
public sealed class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform handle;
    [SerializeField] private MobileFPSController player;
    [SerializeField] private float handleRange = 55f;

    private RectTransform root;
    private Vector2 input;

    private void Awake()
    {
        root = transform as RectTransform;
    }

    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    public void OnDrag(PointerEventData eventData)
    {
        if (root == null || handle == null || player == null)
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                root, eventData.position, eventData.pressEventCamera, out Vector2 local))
            return;

        Vector2 half = root.rect.size * 0.5f;
        input = Vector2.ClampMagnitude(new Vector2(local.x / half.x, local.y / half.y), 1f);
        handle.anchoredPosition = input * handleRange;
        player.SetMoveInput(input);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        input = Vector2.zero;
        if (handle != null)
            handle.anchoredPosition = Vector2.zero;
        if (player != null)
            player.SetMoveInput(Vector2.zero);
    }
}
