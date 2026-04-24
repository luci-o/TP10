using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class picnhescript : MonoBehaviour
{
    public float rotationSpeed = 0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) 
        {
            rotationSpeed = 2;
        }
       transform.Rotate(0, rotationSpeed, 0); 
    }
}
