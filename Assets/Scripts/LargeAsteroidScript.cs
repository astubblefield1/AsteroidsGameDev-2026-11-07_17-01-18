using UnityEngine;

public class LargeAsteroidScript : MonoBehaviour, Asteroids
{
    private int asteroidSpeed = 2;
    private Rigidbody2D asteroidRigidBody;
    private bool needsUpdate = false;
    private Vector2 updatePos = new Vector2();
    public GameObject gameController;
    private int hp = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        asteroidRigidBody = GetComponent<Rigidbody2D>();
        asteroidRigidBody.linearVelocity = transform.up*asteroidSpeed;
        gameController = GameObject.FindWithTag("GameController");
    }

    // Update is called once per frame
    void Update()
    {
        if (needsUpdate)
        {
            transform.position = updatePos;
            needsUpdate = false;
        }
    }
    public float getMinDist()
    {
        return 1f;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject a = collision.gameObject;
        if (a.CompareTag("TopEdge"))
        {
            updatePos = new Vector2(transform.position.x,-4f);
            needsUpdate = true;
        }
        else if (a.CompareTag("BottomEdge"))
        {
            updatePos = new Vector2(transform.position.x,4f);
            needsUpdate = true;
        }
        else if (a.CompareTag("RightEdge"))
        {
            updatePos = new Vector2(-4f, transform.position.y);
            needsUpdate = true;
        }
        else if (a.CompareTag("LeftEdge"))
        {
            updatePos = new Vector2(4f, transform.position.y);
            needsUpdate = true;
        }
        if (a.CompareTag("Bullet"))
        {
            if(hp == 0){
                gameController.GetComponent<GameControllerScript>().largeAsteroidDestroyed(transform.position);
                Destroy(gameObject);
            }
            else
            {
                hp-=1;
            }
        }
    }
}
