using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bala : MonoBehaviour
{
  public float lifeTime = 3f;
  private gameManager gamem;


    void Start()
    {
        Destroy(gameObject, lifeTime);
		gamem = FindObjectOfType<gameManager>();
    }

	private void OnCollisionEnter(Collision collision)
    {
        obj objetivo = collision.gameObject.GetComponent<obj>();

        if (objetivo != null)
        {
          
            if (objetivo.CumpleCondicion())
            {
                Destroy(objetivo.transform.parent.gameObject);   
				gamem.luces = gamem.luces - 1;
				print(gamem.luces);
				
            }
        }      
    }
}
