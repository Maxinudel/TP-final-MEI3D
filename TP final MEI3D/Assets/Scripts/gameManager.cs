using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gameManager : MonoBehaviour
{
    public GameObject puerta;
	public int luces = 3;

    void Update (){
		if(luces == 0){
			Destroy(puerta);
		}
	}
}
