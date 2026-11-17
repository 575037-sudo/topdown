using System.Collections;
using UnityEngine;

public class DeathPar : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void DeletePar()
    {
        StartCoroutine(DelPar());
    }
    
    IEnumerator DelPar()
    {
        yield return new WaitForSeconds(1.13f);
        Destroy(gameObject);
    }


}
