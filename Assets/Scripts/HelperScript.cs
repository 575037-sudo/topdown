using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class HelperScript : MonoBehaviour
{
    
    public void PlayerMove()
    {
        InputAction moveAction;
        Rigidbody2D rb;
        Animator anim;
        Vector2 moveVel;

        float speed = 1;

        moveAction = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        moveVel = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = new Vector2(moveVel.x * speed, moveVel.y * speed);

        if (rb.linearVelocityY > 0)
        {
            anim.SetBool("WalkUp", true);

            if (rb.linearVelocityX > 0)
            {
                anim.SetBool("WalkUp", false);
            }
        }
        if (rb.linearVelocityY < 0)
        {
            anim.SetBool("WalkDown", true);
        }
        if (rb.linearVelocityX > 0)
        {
            anim.SetBool("WalkRight", true);
        }
        if (rb.linearVelocityX < 0)
        {
            anim.SetBool("WalkLeft", true);
        }
        if (rb.linearVelocityX == 0)
        {
            anim.SetBool("WalkLeft", false);
            anim.SetBool("WalkRight", false);
        }
        if (rb.linearVelocityY == 0)
        {
            anim.SetBool("WalkUp", false);
            anim.SetBool("WalkDown", false);
        }
    }


}
