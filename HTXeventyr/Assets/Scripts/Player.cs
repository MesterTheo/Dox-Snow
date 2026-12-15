using UnityEngine;

public class Player : MonoBehaviour
{
    // Variabler
    public float Speed = 5;
    public float hoppekraft = 1;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }



    // Update is called once per frame
    void Update()
    {
        Vector2 retning = new Vector2(0, 0);
        if (Input.GetKey(KeyCode.A))
        {
            retning += new Vector2(-1, 0);
        }

        if (Input.GetKey(KeyCode.D))
        {
            retning += new Vector2(1, 0);
        }
        retning*= Speed;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            retning.y = hoppekraft;
        }
        else
        {
            retning.y = rb.linearVelocity.y;
        }
        rb.linearVelocity = retning;


        Debug.DrawRay(transform.position, Vector3.down*1.05f, Color.red);
    }
}

