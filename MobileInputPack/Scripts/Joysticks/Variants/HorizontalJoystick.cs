using UnityEngine;
using UnityEngine.EventSystems;

public class HorizontalJoystick : BaseJoystick
{
    public override void OnDrag(PointerEventData eventData)
    {
        Vector2 position;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            eventData.pressEventCamera,
            out position
        );

        position /= radius;

        float x = Mathf.Abs(position.x) > deadZone ? position.x : 0f;

        input = new Vector2(x, 0f);

        input.x = Mathf.Clamp(input.x, -1f, 1f);

        handle.anchoredPosition = new Vector2(input.x * radius, 0f);
    }
}