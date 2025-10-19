using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateCamTarget : MonoBehaviour
{
    public Transform player;
    public float rotateSpeed = 3.0f;
    // Update is called once per frame
    void Update()
    {
        transform.position = player.position;
        Rotate();
        
    }

    private void Rotate()
    {
        if (Input.GetMouseButton(1))
        {
            Vector3 rot = transform.rotation.eulerAngles; 
            rot.y += Input.GetAxis("Mouse X") * rotateSpeed; 
            rot.x = 0;
            Quaternion q = Quaternion.Euler(rot); 
            q.z = 0;
            transform.rotation = Quaternion.Slerp(transform.rotation, q, 0.2f); 
        }
    }
}
