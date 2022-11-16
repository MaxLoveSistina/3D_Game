using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooting : MonoBehaviour
{

    public GameObject bullet;
    public Transform generationPoint;
    public float force;
    public int mouseButton;

    Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        RaycastHit hit;
        Ray ray = cam.ScreenPointToRay(new Vector2(Screen.width / 2, Screen.height / 2));
        if(Input.GetMouseButtonDown(mouseButton))
        {
            Vector3 direction;
            if (Physics.Raycast(ray, out hit))
                direction = (hit.point - generationPoint.position).normalized;
            else
                direction = (cam.transform.position + cam.transform.forward * 200 - generationPoint.position).normalized;
            GameObject blt = Instantiate(bullet, generationPoint.position, generationPoint.rotation);
            blt.GetComponent<Rigidbody>().AddForce(direction * force);
            Destroy(blt, 5);
        }
    }
 

}
