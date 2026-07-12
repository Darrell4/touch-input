using UnityEngine;
using UnityEngine.EventSystems;

public abstract class BaseJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("References")]
    public RectTransform background;
    public RectTransform handle;

    [Header("Settings")]
    public float radius = 100f;
    public float deadZone = 0.05f;

    protected Vector2 input = Vector2.zero;

    public Vector2 Direction => input;

    protected virtual void Start()
    {
        handle.anchoredPosition = Vector2.zero;
    }

    public virtual void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public virtual void OnDrag(PointerEventData eventData)
    {
        Vector2 position;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            eventData.pressEventCamera,
            out position
        );

        position /= radius;

        input = position.magnitude > deadZone ? position : Vector2.zero;
        input = Vector2.ClampMagnitude(input, 1f);

        handle.anchoredPosition = input * radius;
    }

    public virtual void OnPointerUp(PointerEventData eventData)
    {
        input = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }
}