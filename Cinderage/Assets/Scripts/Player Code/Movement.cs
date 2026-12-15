using UnityEngine;
using UnityEngine.EventSystems;

public class Movement : MonoBehaviour

{
    public float Speed = 5f;
    public Rigidbody2D rigidbody;
    public Vector2 sidste_retning = Vector2.zero;

    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        Vector2 retning = new Vector2(0, 0);
        if (Input.GetKey(KeyCode.W))
        {
            retning += new Vector2(0, 1);
        }
               
        if (Input.GetKey(KeyCode.S))
        {
            retning += new Vector2(0, -1);
        }
       
        if (Input.GetKey(KeyCode.A))
        {
            retning += new Vector2(-1, 0);
        }

        if (Input.GetKey(KeyCode.D))
        {
            retning += new Vector2(1, 0);
        }


        retning = retning.normalized; //Den laver basically en enhedscirkel

        sidste_retning = retning; //den gemmer den sidste retning du har trykket, så at det er nemmere at bestemme cinderellas animation.

        retning *= Speed;

        rigidbody.linearVelocity = retning;

    }
   
}
