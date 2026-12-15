using JetBrains.Annotations;
using UnityEngine;

public class Walljumping : MonoBehaviour
{
    public float jumpForce = 10f;
    public LayerMask wallLayer;
    private Rigidbody2D rb;
    private bool isNearWall = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isNearWall) 
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & wallLayer) != 0) 
        {
            isNearWall = true;
        }
    }
  void OnCollisionExit2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & wallLayer) != 0)
        {
            isNearWall = false;
        }
    }
}
