using UnityEngine;
using UnityEngine.EventSystems;

/*OBSOLETE FOR ARCHIVE*/
public interface IPointerExitHandler : IEventSystemHandler
{
    void OnPointerExit(PointerEventData eventData);
}