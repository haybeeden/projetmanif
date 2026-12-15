using UnityEngine;
using UnityEngine.EventSystems;

public interface IPointerExitHandler : IEventSystemHandler
{
    void OnPointerExit(PointerEventData eventData);
}