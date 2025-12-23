using UnityEngine;

public class PlayerWalk : MonoBehaviour
{
    
    public void WalkHorizontal(VariableJoystick joystick , Animator ani,bool isWalk,GameObject modelPlayer, Rigidbody rb,float moveSpeed)//
    {
     
      if(joystick.Horizontal > 0)
      {
        
        isWalk = true;
        modelPlayer.transform.eulerAngles = new Vector3(0,90,0);
        rb.linearVelocity = new Vector3(joystick.Horizontal * moveSpeed, rb.linearVelocity.y, 0);      

      }
      else if(joystick.Horizontal < 0)
      {
        
        isWalk = true;
        modelPlayer.transform.eulerAngles = new Vector3(0,-90,0);
        rb.linearVelocity = new Vector3(joystick.Horizontal * moveSpeed, rb.linearVelocity.y, 0);
        
      }
      if(joystick.Horizontal == 0)
      {
        
        isWalk = false;
      }
        ani.SetBool("Walk", isWalk);
    }

}
