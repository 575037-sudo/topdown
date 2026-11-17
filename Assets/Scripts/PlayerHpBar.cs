using UnityEngine;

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

    public void HpSegments()
    {
        if (PlayerScript.playerHealth == 0)
        {
            anim.SetBool("0", true);
        }

        if (PlayerScript.playerHealth > 20 && PlayerScript.playerHealth < 25)
        {
            anim.SetBool("20", true);
        }

        if(PlayerScript.playerHealth > 40 && PlayerScript.playerHealth < 45)
        {
            anim.SetBool("40", true);
        }

        if(PlayerScript.playerHealth > 60 && PlayerScript.playerHealth < 65)
        {
            anim.SetBool("60", true);
        }


        if(PlayerScript.playerHealth > 80 && PlayerScript.playerHealth < 85)
        {
            anim.SetBool("80", true);
        }

        if (PlayerScript.playerHealth == 100)
        {
            anim.SetInteger("Hp", 100);
        }
    }
   
}
