using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    Transform target;
    [SerializeField] float speed = 100f;
    void Start()
    {
         target = FindObjectOfType<PlayerScript>().transform;
    }

    void Update()
    {
          if (target != null && target.position.y > transform.position.y)
          {
            Vector3 newPos = new Vector3(
                transform.position.x,
                target.position.y,
                transform.position.z
                );
            transform.position = Vector3.Lerp(transform.position, newPos, speed);
          }
    }
}
