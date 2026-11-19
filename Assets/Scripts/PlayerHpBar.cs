using UnityEngine;
using UnityEngine.UI;

public class PlayerHpBar : MonoBehaviour
{
    public PlayerScript PlayerScript;
    Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    /*
    public void HpSegments()
    {
        
        if (PlayerScript.playerHealth <= 0)
        {
            anim.SetInteger("Hp", 0);
        }

        if (PlayerScript.playerHealth > 20 && PlayerScript.playerHealth < 25)
        {
            anim.SetInteger("Hp", 20);
        }

        if(PlayerScript.playerHealth > 40 && PlayerScript.playerHealth < 45)
        {
            anim.SetInteger("Hp", 40);
        }

        if(PlayerScript.playerHealth > 60 && PlayerScript.playerHealth < 65)
        {
            anim.SetInteger("Hp", 60);
        }


        if(PlayerScript.playerHealth > 80 && PlayerScript.playerHealth < 85)
        {
            anim.SetInteger("Hp", 80);
        }

        if (PlayerScript.playerHealth == 100)
        {
            anim.SetInteger("Hp", 100);
        }
        else
        {
            anim.SetInteger("Hp", 120);
        }
        */
    }
   
}
