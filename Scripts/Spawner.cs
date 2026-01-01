using UnityEngine;

public class Spawner : MonoBehaviour
{
    public bool Operation = true;
    public float time; 
    private float timeC;

    public static Spawner instance; 
    void Start()
    {
        instance = this;
        timeC = time;
    }
    void Update()
    {
        if (Operation)
        {
            time -= Time.deltaTime;
            if(time <= 2f)
            {
                Spowner();
                time = timeC;
            }
        }
        
    }

    void Spowner()
    {
        Instantiate(Pipe_movement.instance).transform.position = transform.position;
    }
}
