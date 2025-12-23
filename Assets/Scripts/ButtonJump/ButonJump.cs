using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonDownHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Button button; 
    public bool isPressed;
    public AudioSource jumpSound;

    
    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        jumpSound.enabled = true;
        jumpSound.Play();

    }
    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
    }
}
