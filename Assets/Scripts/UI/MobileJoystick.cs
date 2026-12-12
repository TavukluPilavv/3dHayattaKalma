using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] RectTransform handle;
    [SerializeField] float radius=75f;
    public Action<Vector2> OnValueChanged;
    RectTransform area;
    void Awake(){area=GetComponent<RectTransform>();}
    public void SetHandle(RectTransform value){handle=value;}
    public void OnPointerDown(PointerEventData eventData){OnDrag(eventData);}
    public void OnDrag(PointerEventData eventData)
    {
        if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(area,eventData.position,eventData.pressEventCamera,out var point))return;
        Vector2 value=Vector2.ClampMagnitude(point/radius,1f);
        if(handle)handle.anchoredPosition=value*radius;
        OnValueChanged?.Invoke(value);
    }
    public void OnPointerUp(PointerEventData eventData){if(handle)handle.anchoredPosition=Vector2.zero;OnValueChanged?.Invoke(Vector2.zero);}
}