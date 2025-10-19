using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveCam : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform target;
    public float zoomSpeed = 0.5f;

    public float dist = 5.0f;
    public float height = 3.0f;
    float dampRotate = 0.5f;
    Transform tr;

    void Start()
    {
        tr = GetComponent<Transform>();
    }

    void LateUpdate()
    {
        CamZoom();
        CamHeightSet();
        float currYAngle = Mathf.LerpAngle(tr.eulerAngles.y, target.eulerAngles.y, dampRotate * Time.deltaTime);
        Quaternion rot = Quaternion.Euler(0, currYAngle, 0);

        tr.position = target.position - (rot * Vector3.forward * dist) + (Vector3.up * height);
        tr.LookAt(target);
    }
    private void CamZoom()
    {
        dist += Input.GetAxis("Mouse ScrollWheel") * -1 * zoomSpeed;
       
    }
    private void CamHeightSet() {
        if (Input.GetMouseButton(2)) {
            height += -1 * Input.GetAxis("Mouse Y") * zoomSpeed;
        }
    }
    
}
