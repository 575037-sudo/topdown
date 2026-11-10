using System.Diagnostics.CodeAnalysis;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class HelperScript : MonoBehaviour
{

    public void PlayerMove()
    {
        InputAction moveAction;
        InputAction attackAction;
        Rigidbody2D rb;
        Animator anim;
        Vector2 moveVel;

        float speed = 1;

        moveAction = InputSystem.actions.FindAction("Move");
        attackAction = InputSystem.actions.FindAction("Attack");

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        moveVel = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = new Vector2(moveVel.x * speed, moveVel.y * speed);



        if (rb.linearVelocityX == 0 && rb.linearVelocityY == 0)
        {
            anim.SetBool("BeIdle", true);

        }
        else anim.SetBool("BeIdle", false);

        if (rb.linearVelocityY > 0)
        {
            anim.SetBool("WalkUp", true);

            if (rb.linearVelocityX > 0 || rb.linearVelocityX < 0)
            {
                anim.SetBool("WalkUp", false);
            }
        }
        if (rb.linearVelocityY < 0)
        {
            anim.SetBool("WalkDown", true);
            if (rb.linearVelocityX > 0 || rb.linearVelocityX < 0)
            {
                anim.SetBool("WalkDown", false);
            }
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

        // up attack
        if (attackAction.WasPressedThisFrame() && rb.linearVelocityY > 0)
        {
            anim.SetBool("AttackUp", true);

        }
        if (attackAction.WasPressedThisFrame()&& rb.linearVelocityY < 0)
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
        else
        {
            anim.SetBool("AttackUp", true);
            anim.SetBool("AttackDown", true);
            anim.SetBool("AttackLeft", true);
            anim.SetBool("AttackRight", true);
        }

    }

}
