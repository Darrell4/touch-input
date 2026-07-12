using UnityEngine;
using UnityEngine.EventSystems;

public class FloatingJoystick : BaseJoystick
{
    protected override void Start()
    {
        base.Start();
        background.gameObject.SetActive(false);
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        // place joystick where user touched
        background.position = eventData.position;

        background.gameObject.SetActive(true);

        base.OnPointerDown(eventData);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);

        background.gameObject.SetActive(false);
    }
}