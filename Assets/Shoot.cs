
using UnityEngine;

public class Shoot : MonoBehaviour
{
    public GameObject bullet;
    public Transform firePoint;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameObject b = Instantiate(bullet, firePoint.position, Quaternion.identity);

            Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.right * 10f;
        }
    }
}