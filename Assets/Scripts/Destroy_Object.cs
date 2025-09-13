using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destroy_Object : MonoBehaviour
{
    private GameObject Player;

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Space_Ship");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Border") { 
          Destroy(this.gameObject);
        }
       else if(collision.tag == "Space_Ship")
        {
            Destroy(Player.gameObject); 
        }
    }
}
