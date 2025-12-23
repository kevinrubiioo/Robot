using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShotButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool isShooting;    

    public void OnPointerDown(PointerEventData eventData)
    {
        isShooting = true;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        isShooting = false;
    }
}
