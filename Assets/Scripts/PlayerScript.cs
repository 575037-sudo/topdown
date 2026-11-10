using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    InputAction crouchAction;
    Animator anim;
    InputAction attackAction;
    HelperScript helper;
    SpriteRenderer sr;


    public GameObject weapon;

    private Vector2 moveVel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        helper = gameObject.AddComponent<HelperScript>();
        attackAction = InputSystem.actions.FindAction("Attack");
        crouchAction = InputSystem.actions.FindAction("Crouch");
    


        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {

     
        helper.PlayerMove();
        PlayerCrouch();





    }

    void PlayerCrouch()
    {

        if (crouchAction.WasPressedThisFrame())
        {
            anim.SetBool("Crouch", true);
     
        }
        if(crouchAction.WasReleasedThisFrame())
        {
            anim.SetBool("Crouch", false);
 
        }
        

        
                
    }
            
}




