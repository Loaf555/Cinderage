using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    public Transform PlayerTransform;
    Rigidbody2D rb;
    public float speed = 60f;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       rb = GetComponent<Rigidbody2D>(); 
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 direction = PlayerTransform.position - transform.position;
        direction = direction.normalized;
        rb.linearVelocity = direction * speed;
    }
}
