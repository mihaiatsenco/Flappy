using UnityEngine;

public class TubeMove : MonoBehaviour
{
    PlayerMovement check;
    Rigidbody2D rb;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Dead"))
        {
            Destroy(gameObject);
        }       
    }

    private void Start()
    {
        check = FindAnyObjectByType<PlayerMovement>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (check.isEnd) return; rb.constraints = RigidbodyConstraints2D.FreezeAll;
        transform.Translate(-5f * Time.deltaTime,0f,0f);
    }
}
