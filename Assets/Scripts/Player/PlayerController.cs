using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    //COMPONENTS
    [SerializeField] VariableJoystick joystick;
    [SerializeField] Rigidbody rb;
    public GameObject modelPlayer;
    [SerializeField] bool isWalk;
    public Animator ani;

    //GAMEOBJECTS AND TRANSFORMS
    [SerializeField] GameObject bulletPrefab;

    //CLASS REFERENCES
    [SerializeField] PlayerWalk playerWalk;
    [SerializeField] ButtonDownHandler botonJump;   
    [SerializeField] ShotButton shotButton; 
    [SerializeField] Jump jump;
    [SerializeField] Shot shot;

    //MOVE VARIABLES
    //walking
    [SerializeField] float moveSpeed;

    //jumping
    [SerializeField] bool isGrounded;
    [SerializeField] Transform tragetGround;
    [SerializeField] Vector3 SizeBoxGround;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float jumpForce;
    
    //GameObjectFron 
    [SerializeField] Transform CubeFront;
    [SerializeField] Vector3 SizeBoxFront;
    [SerializeField] bool isFront;

    //Sounds
    [SerializeField] AudioSource walkSound;
    //[SerializeField] AudioSource jumpSound;
    [SerializeField] AudioSource shotSound;
   
    void Start()
    {
        //start component references
        rb = GetComponent<Rigidbody>();
        walkSound = GetComponent<AudioSource>();

        //start class references
        playerWalk = new PlayerWalk();
        jump = new Jump();
        shot = new Shot();

        //Find Objects in Scene
        botonJump = FindObjectOfType<ButtonDownHandler>();
        shotButton = FindObjectOfType<ShotButton>();

        
        
    }
    void Update()
    {   
        //WALKING
        playerWalk.WalkHorizontal(joystick,ani,isWalk, modelPlayer,rb,moveSpeed);

        //JUMPING
        isGrounded = Physics.CheckBox(tragetGround.position,SizeBoxGround,Quaternion.identity,groundLayer);
        jump.JumpAction(ani,isGrounded,botonJump.isPressed); 

        //ATTACKING
        shot.Shoot(ani,shotButton,rb,bulletPrefab,transform,shotSound);

        isFront = Physics.CheckBox(CubeFront.position,SizeBoxFront,Quaternion.identity,groundLayer);
        if(isFront)
        {
           rb.AddForce(Vector3.down * 0.2f, ForceMode.Impulse);
        }
     
        
    }
    public void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(tragetGround.position,SizeBoxGround);
        Gizmos.DrawWireCube(CubeFront.position,SizeBoxFront);
    }
        public void JumpForce()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        
    }
    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.name == "Fall")
        {
            SceneManager.LoadScene("SampleScene");
        }
        if(other.gameObject.name == "PortalPrefab(Clone)"|| other.gameObject.name == "PortalPrefab")
        {
            SceneManager.LoadScene("Level2");
        }
    }

}
