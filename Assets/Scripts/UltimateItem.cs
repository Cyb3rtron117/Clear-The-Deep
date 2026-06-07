using UnityEngine;
using UnityEngine.InputSystem;

public class UltimateItem : MonoBehaviour //everything here is the same as the normal item. But the value, colour and gravity are predetermined.
                                          //It also doesnt activate the spawner. It runs the BigScore function instead of the regular score function
{
    public int value;
    public Rigidbody2D rb;
    private GameObject Player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        value = 10;
        rb.gravityScale = 5;

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Boat")
        {
            print("collided");            

            collision.gameObject.GetComponent<Score>().AddScore(value, 10);
            if (transform.parent != null) //if the player is holding the barrel
            {
                Player.GetComponent<Grabbing>().ReleaseItem(true); //release the object from the player, and make it delete the barrel
            }
            else
            {
                Destroy(gameObject); //otherwise just delete
            }
        }
    }
}
