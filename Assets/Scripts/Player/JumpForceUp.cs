using System;
using UnityEngine;

public class JumpForceUp : MonoBehaviour
{
    [SerializeField] PlayerController playerController;
    
    
    void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
    }

    // Update is called once per frame
    public void OnJumpForce()
    {
        playerController.JumpForce();
                
    }
}
