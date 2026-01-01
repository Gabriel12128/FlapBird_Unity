using JetBrains.Annotations;
using UnityEngine;

public class Pipe_movement : MonoBehaviour
{
   public float Speed;
   public float Max;
   public float Min;
   
   private Rigidbody2D rig;
 
    
    public static Pipe_movement instance;

    void Start()
    {
        instance = this;

        rig = GetComponent<Rigidbody2D>();

        float height = Random.Range(Max,Min);

        transform.position = new Vector3(transform.position.x, height, 0f);
        
    }

    void Update()
    {
        
        
            Move();
        
        
    }

    void Move()
    {
        rig.linearVelocity = new Vector2(-1f * Speed, rig.linearVelocityY);
    }



    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Finish")
        {
            Destroy(gameObject);
        }
    }

    
}
