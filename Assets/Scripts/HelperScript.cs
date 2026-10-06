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

        if (rb.linearVelocityX != 0 || rb.linearVelocityY != 0)
        {
            anim.SetBool("Walk", true);

        }
        else
        {
            anim.SetBool("Walk", false);
        }
    }


}
