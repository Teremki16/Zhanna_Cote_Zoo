using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    float dir;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        dir = Input.GetAxis("Horizontal");
    }
   
    private void FixedUpdate()
    {
        Vector2 velocity = rb.velocity;
        velocity.x = speed * dir;
        rb.velocity = velocity;
    }
}
