using UnityEngine;

public class PeggleScript : MonoBehaviour
{
    public int peggleHealth = 3;

    void Start()
    {
        
    }

    void Update()
    {
       
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Ball")
        {
            peggleHealth--;
            
            if(peggleHealth <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
