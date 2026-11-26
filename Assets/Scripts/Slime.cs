using JetBrains.Annotations;
using System.Collections;
using Unity.U2D.Physics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AdaptivePerformance;


public class Slime : MonoBehaviour
{
    public PlayerScript PlayerScript;
    public DeathPar DeathPar;
    public GameObject DeathParticle;

    public int SlimeHealth;
    public float alpha = 1.0f;
    public float fadeSpeed = 0.1f;



    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SlimeHealth = 5;
    }

    // Update is called once per frame
    void Update()
    {

        
    }

    public void OnTriggerEnter2D(Collider2D DamageMob)
    {
        if (DamageMob.gameObject.CompareTag("PlayerAttack"))
        {
            int dmg = Random.Range(1, 3);
            SlimeHealth = SlimeHealth - dmg;
            print(SlimeHealth);
            if (SlimeHealth <= 0)
            {
                Manager.slimeCount = Manager.slimeCount - 1;
                print(Manager.slimeCount);
                DeathParticle.SetActive(true);
                StartCoroutine(WaitForDestroy());
                
            }
        }
    }
    public void OnTriggerExit2D(Collider2D other)
    {

        if (other.gameObject.CompareTag("PlayerAttack"))
        {
            int atkPlayer = Random.Range(1, 2);
            if(atkPlayer == 1)
            {
                PlayerScript.PlayerTakeDamage();
            }
            
        }
    }


    IEnumerator WaitForDestroy()
    {
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);

        DeathPar.DeletePar();
        
        
    }


}
