using System.Collections;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class PlayerScript : MonoBehaviour
{
    public Faileds Faileds;
    public Light2D light;
    public Slime Slime;
    Animator anim;
    InputAction attackAction;
    InputAction moveAction;
    HelperScript helper;
    SpriteRenderer sr;
    Rigidbody2D rb;
    

    public GameObject weaponColliderUp;
    public GameObject weaponColliderDown;
    public GameObject weaponColliderLeft;
    public GameObject weaponColliderRight;

    public GameObject FAILED;
    public GameObject Death;

    public int playerHealth;
    public int playerLives;






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        helper = gameObject.AddComponent<HelperScript>();
        attackAction = InputSystem.actions.FindAction("Attack");
        moveAction = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        

        sr = GetComponent<SpriteRenderer>();
        
     
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMove();
        PlayerAttack();


    }
    public void PlayerMove()
    {
        float speed = 1;
        Vector2 moveVel;
        moveVel = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = new Vector2(moveVel.x * speed, moveVel.y * speed);

        // Idle 
        if (rb.linearVelocityX == 0 && rb.linearVelocityY == 0)
        {
            anim.SetBool("BeIdle", true);

        }
        else anim.SetBool("BeIdle", false);
        // Up
        if (rb.linearVelocityY > 0)
        {
            anim.SetBool("WalkUp", true);
            // if moving left or right the up animation stops so the corresponding direction animation can start
            if (rb.linearVelocityX > 0 || rb.linearVelocityX < 0)
            {
                anim.SetBool("WalkUp", false);
            }
        }
        // Down
        if (rb.linearVelocityY < 0)
        {
            anim.SetBool("WalkDown", true);
            // if moving left or right the down animation stops so the corresponding direction animation can start
            if (rb.linearVelocityX > 0 || rb.linearVelocityX < 0)
            {
                anim.SetBool("WalkDown", false);
            }
        }
        // Right
        if (rb.linearVelocityX > 0)
        {
            anim.SetBool("WalkRight", true);
        }
        // Left
        if (rb.linearVelocityX < 0)
        {
            anim.SetBool("WalkLeft", true);
        }
        // stops left and right animations if player isnt moving those directions
        if (rb.linearVelocityX == 0)
        {
            anim.SetBool("WalkLeft", false);
            anim.SetBool("WalkRight", false);
        }
        // stops the up and down animations if the player isnt moving those directions
        if (rb.linearVelocityY == 0)
        {
            anim.SetBool("WalkUp", false);
            anim.SetBool("WalkDown", false);
        }
    }

    public void PlayerAttack()
    {
        if (attackAction.WasPressedThisFrame() && rb.linearVelocityY > 0)
        {
            anim.SetBool("AttackUp", true);

        }
        if (attackAction.WasPressedThisFrame() && rb.linearVelocityY < 0)
        {
            anim.SetBool("AttackDown", true);
        }
        if (attackAction.WasPressedThisFrame() && rb.linearVelocityX > 0)
        {
            anim.SetBool("AttackRight", true);
        }
        if (attackAction.WasPressedThisFrame() && rb.linearVelocityX < 0)
        {
            anim.SetBool("AttackLeft", true);
        }
        else if (attackAction.WasReleasedThisFrame())
        {
            anim.SetBool("AttackUp", false);
            anim.SetBool("AttackDown", false);
            anim.SetBool("AttackLeft", false);
            anim.SetBool("AttackRight", false);


        }

    }

    public void EnableUpCollider()
    {
        weaponColliderUp.SetActive(true);
        print("Enabled");
    }
    public void EnableDownCollider()
    {
        weaponColliderDown.SetActive(true);
    }
    public void EnableLeftCollider()
    {
        weaponColliderLeft.SetActive(true);
    }
    public void EnableRightCollider()
    {
        weaponColliderRight.SetActive(true);
    }
    public void DisableAttackCollider()
    {
        weaponColliderUp.SetActive(false);
        weaponColliderDown.SetActive(false);
        weaponColliderLeft.SetActive(false);
        weaponColliderRight.SetActive(false);
        print("Disabled");
    }

    public void PlayerTakeDamage()
    {
        playerHealth = playerHealth - 10;
        print(playerHealth);
        if (playerHealth == 0)
        {
            
            playerLives = playerLives - 1;

            StartCoroutine(FadeDeath());



        }
        if (playerHealth <= 0 && playerLives == 0)
        {

            FAILED.SetActive(true);
            StartCoroutine(Ended());

        }
        if (playerHealth == 0)
        {

            Death.SetActive(true);
            StartCoroutine(Waiting());
            

        }


    }
            IEnumerator FadeDeath()
        {
            light.intensity = (0.75f);
            yield return new WaitForSeconds(0.25f);
            light.intensity = (0.50f);
            yield return new WaitForSeconds(0.25f);
            light.intensity = (0.25f);
            yield return new WaitForSeconds(0.25f);
            light.intensity = (0f);
            gameObject.transform.position = new Vector3(-6.495f, -5.812f, 0f);
            playerHealth = 100;
            yield return new WaitForSeconds(0.25f);
            light.intensity = (0.25f);
            yield return new WaitForSeconds(0.25f);
            light.intensity = (0.50f);
            yield return new WaitForSeconds(0.25f);
            light.intensity = (0.75f);
            yield return new WaitForSeconds(0.25f);
            light.intensity = (1f);
            
        }
    IEnumerator Waiting()
    {
        yield return new WaitForSeconds(2f);
        Death.SetActive(false);
    }
    IEnumerator Ended()
    {
        yield return new WaitForSeconds(2f);
        InputSystem.DisableDevice(Keyboard.current);
    }


}

 

    



