using UnityEngine;
using UnityEngine.EventSystems;

public class TouchField : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public Vector2 Delta { get; private set; }

    private Vector2 lastPosition;
    private bool pressed;

    public void OnPointerDown(PointerEventData eventData)
    {
        pressed = true;
        lastPosition = eventData.position;
        Delta = Vector2.zero;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!pressed) return;

        Vector2 currentPosition = eventData.position;

        Delta = currentPosition - lastPosition;

        lastPosition = currentPosition;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        pressed = false;
        Delta = Vector2.zero;
    }
}