using UnityEngine;

public class Jump 
{
    public void JumpAction(Animator ani, bool isGrounded, bool isPressed)
    {
        if (isGrounded && isPressed)
        {
            ani.SetBool("Jump", true);            
        }
        else
        {
            ani.SetBool("Jump", false);
        }    
    }

}
