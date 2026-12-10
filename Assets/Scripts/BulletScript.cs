using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public int bulletSpeed = 7;
    private Rigidbody2D bulletRigidBody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bulletRigidBody = GetComponent<Rigidbody2D>();
        bulletRigidBody.linearVelocity = transform.up*bulletSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject a = collision.gameObject;
        if (a.CompareTag("TopEdge")|| a.CompareTag("BottomEdge") || a.CompareTag("RightEdge")|| a.CompareTag("LeftEdge")||a.CompareTag("Asteroid"))
        {
            Destroy(gameObject);
        }
    }
}
