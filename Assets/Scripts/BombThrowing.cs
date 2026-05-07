using UnityEngine;

public class BombThrowing : MonoBehaviour
{
    public GameObject bombPrefab;
    public Transform spawnPoint;
    public float throwForce = 10f;

    void OnAttack()
    {
        ThrowBomb();
    }

    void ThrowBomb()
    {
        GameObject bomb = Instantiate(bombPrefab, spawnPoint.position, spawnPoint.rotation);
        Rigidbody2D bombRB = bomb.GetComponent<Rigidbody2D>();
        bombRB.AddForce(spawnPoint.right * throwForce);
    }

}
