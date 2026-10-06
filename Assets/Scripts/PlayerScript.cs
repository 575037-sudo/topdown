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

        Projectile();
        helper.PlayerMove();
        PlayerCrouch();





    }
    void Projectile()
    {
        if (attackAction.WasPressedThisFrame())
        {
            GameObject clone;
            clone = Instantiate(weapon, transform.position, transform.rotation);

            Rigidbody2D rb = clone.GetComponent<Rigidbody2D>();

            rb.linearVelocity = new Vector2(1, 0);

            rb.transform.position = new Vector3(transform.position.x, transform.position.y + 0, transform.position.z + 1);
        }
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




