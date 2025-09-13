using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Forward_Movement : MonoBehaviour
{

    public Rigidbody2D rigidBody;


    // Start is called before the first frame update
 

    // Update is called once per frame
    void Update()
    {
       // if (Input.GetKeyDown(KeyCode.RightArrow) == true)
       // {

       //   rigidBody.velocity = new Vector2(2f, 0f);
      //  }


        if (Input.GetKeyDown(KeyCode.UpArrow) == true)
        {

            rigidBody.velocity = Vector2.up * 4;
        }


        if (Input.GetKeyDown(KeyCode.DownArrow) == true)
        {

            rigidBody.velocity = Vector2.up * -4;
        }








    }
}
