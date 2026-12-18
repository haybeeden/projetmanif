using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.InputSystem;

public class MovePage : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    //// permet de bouger (drag) une page internet avec la souris
    private RectTransform pageTransform;
    private Vector2 mouseOffset;
    public bool isDragged = false;
    private float minX = 420;
    private float maxX = 785;
    private float minY = 320;
    private float maxY = 415;

    void Awake()
    {
        pageTransform = GetComponent<RectTransform>(); // pour get transform et position du gameObject qui est la page
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        mouseOffset = (Vector2)pageTransform.position - Mouse.current.position.ReadValue();
        isDragged = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isDragged)
        {
            Vector2 newPos = Mouse.current.position.ReadValue() + mouseOffset;

            newPos.x = Mathf.Clamp(newPos.x, minX, maxX);
            newPos.y = Mathf.Clamp(newPos.y, minY, maxY);

            pageTransform.position = newPos;
            pageTransform.SetAsLastSibling();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragged = false;
    }
}
