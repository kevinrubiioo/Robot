using System;
using UnityEngine;

public class Shot: MonoBehaviour
{
    
    public void Shoot(Animator ani, ShotButton shotButton, Rigidbody rb, GameObject bulletPrefab, Transform transform,AudioSource shotSound)
    {
        
        if (shotButton.isShooting)  
        {
            ani.SetBool("Shot", true);
            shotSound.enabled = true;
            shotSound.Play();            
        }
        else
        {
            ani.SetBool("Shot", false);
           
        }    
    }


}
