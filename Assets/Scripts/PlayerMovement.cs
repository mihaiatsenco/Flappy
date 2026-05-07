using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D rb;

    [SerializeField] float jumpHeight = 2f;
    [HideInInspector] public bool isEnd = false;
    [SerializeField] GameObject endScreen;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        isEnd = false;
    }

    void OnJump(InputValue value)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpHeight);
        /* 
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(0, upForce)); 
         */
    }


    private void Update()
    {
        if (isEnd) return;
        RotateSprite();
    }

    void RotateSprite()
    {
        float angle = rb.linearVelocity.y * 3f;
        angle = Mathf.Clamp(angle, -60f, 30f);

        transform.rotation = Quaternion.Euler(0f,0f,angle);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Dead"))
        {
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            GetComponent<PlayerInput>().enabled = false;
            isEnd = true;
            StopGame();
        }
    }


    public void StopGame()
    {
        endScreen.SetActive(true);
    }
}
