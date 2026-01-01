using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rig;
    public float JumpForce;
    public float TurningSpeed;

    void Start()
    {
        rig = GetComponent<Rigidbody2D>();
    }

   
    void Update()
    {
        Jump();
        GameControler.gameOver.ScoreUpdate();
    }

    void Jump()
    {
        transform.Rotate(0f , 0f, TurningSpeed * Time.deltaTime);

        if(Input.GetButtonDown("Jump"))
        {
            rig.AddForce(new Vector2(0f, JumpForce), ForceMode2D.Impulse);
            transform.eulerAngles = new Vector3(0f,0f, 15f);
            
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.layer == 6)
        {
            Destroy(gameObject);
            GameControler.gameOver.ShowGameOver();
            Spawner.instance.Operation = false;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == 7)
        {
            GameControler.gameOver.Highscore += 1;
        }

        if(collision.gameObject.layer == 8)
        {
            Destroy(gameObject);
            GameControler.gameOver.ShowGameOver();
            Spawner.instance.Operation = false;
        }
    }
}
