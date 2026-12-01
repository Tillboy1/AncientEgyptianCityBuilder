using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIToolTip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public int ToolTipType;
    public Vector2 CustomOfset;
    public CityUI Manager;

    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        Manager.ShowToolTip(ToolTipType, CustomOfset);
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        Manager.HideToolTip();
    }
}
