using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera_Movement : MonoBehaviour
{
    public float Cameraspeed;


    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(Cameraspeed + Time.deltaTime, 0, 0);
    }
}
