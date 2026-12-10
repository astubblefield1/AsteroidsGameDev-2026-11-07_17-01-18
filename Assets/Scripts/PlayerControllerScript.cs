using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerScript : MonoBehaviour
{
    private Rigidbody2D playerRigidBody;
    public int speed;
    public int rotationSpeed = 100;
    public Sprite hp0;
    public Sprite hp1;
    public Sprite hp2;
    public Sprite hp3;
    private Vector2 updatePos;
    private bool needsUpdate;
    public GameObject bullet;
    private int hp = 0;
    private float invincibilityTimer = 0;
    private bool invincible = false;
    private bool hitTaken = false;
    void Start()
    {
        playerRigidBody = GetComponent<Rigidbody2D>();
        needsUpdate = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (needsUpdate)
        {
            transform.position = updatePos;
            needsUpdate = false;
        }
        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
        {
            transform.Rotate(new Vector3(0, 0, 1) * Time.deltaTime * rotationSpeed, Space.World);
        }
        if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
        {
            transform.Rotate(new Vector3(0, 0, -1) * Time.deltaTime * rotationSpeed, Space.World);
        }
        if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed)
        {
            playerRigidBody.linearVelocity = transform.up*speed;
        }
        if (Keyboard.current.upArrowKey.wasReleasedThisFrame || Keyboard.current.wKey.wasReleasedThisFrame)
        {
            playerRigidBody.linearVelocity = new Vector2(0,0);
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Instantiate(bullet, this.transform.position, this.transform.rotation);
        }
        if (invincibilityTimer > 0)
        {
            invincibilityTimer-=Time.deltaTime;
        }else{
            invincible = false;
        }
        if (hitTaken)
        {
            updateSprite();
            hitTaken = false;
        }
    }
    private void updateSprite()
    {
        if(hp==0)
        {
            hp = 1;
            GetComponent<SpriteRenderer>().sprite = hp1;
        }
        else if(hp==1)
        {
            hp = 2;
            GetComponent<SpriteRenderer>().sprite = hp2;
        }
       else if(hp==2)
        {
            hp = 3;
            GetComponent<SpriteRenderer>().sprite = hp3;
        }
        else
        {
            hp = 0;
            needsUpdate = true;
            updatePos = new Vector2(0,0);
            invincibilityTimer = 4;
            GetComponent<SpriteRenderer>().sprite = hp0;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject a = collision.gameObject;
        if (a.CompareTag("TopEdge"))
        {
            updatePos = new Vector2(transform.position.x,-4.5f);
            needsUpdate = true;
        }
        else if (a.CompareTag("BottomEdge"))
        {
            updatePos = new Vector2(transform.position.x,4.5f);
            needsUpdate = true;
        }
        else if (a.CompareTag("RightEdge"))
        {
            updatePos = new Vector2(-4.5f, transform.position.y);
            needsUpdate = true;
        }
        else if (a.CompareTag("LeftEdge"))
        {
            updatePos = new Vector2(4.5f, transform.position.y);
            needsUpdate = true;
        }
        if (a.CompareTag("Asteroid")&&!invincible)
        {
            hitTaken = true;
            invincible = true;
            invincibilityTimer = 2;
        }
    }
}
