using UnityEngine;
using UnityEngine.EventSystems;

public class DynamicJoystick : BaseJoystick
{
    public float moveThreshold = 50f;

    private Vector2 startPosition;

    protected override void Start()
    {
        base.Start();
        startPosition = background.anchoredPosition;
    }

    public override void OnDrag(PointerEventData eventData)
    {
        Vector2 position;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            eventData.pressEventCamera,
            out position
        );

        float distance = position.magnitude;

        if (distance > moveThreshold)
        {
            Vector2 offset = position.normalized * (distance - moveThreshold);
            background.anchoredPosition += offset;
        }

        base.OnDrag(eventData);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);

        // snap joystick back to its original location
        background.anchoredPosition = startPosition;
    }
}