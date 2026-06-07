using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Item : MonoBehaviour
{
    private GameObject Player;

    public int value; //how valuable is it, how many points will it give
    public Rigidbody2D rb; //going to use which rigidbody

    public Sprite barrel1;
    public Sprite barrel2;
    public Sprite barrel3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        value = Random.Range(1, 4);
        switch (value) //switch to check the 3 different cases
        {
            case 1: //if it has a value of 1, it will have a grey colour and a gravity scale of 1 (light)
                //gameObject.GetComponent<SpriteRenderer>().color = new Color(0.6226415f, 0.6097188f, 0.6097188f);
                gameObject.GetComponent<SpriteRenderer>().sprite = barrel1;
                rb.gravityScale = 1;
                break;           
            case 2: //if it has a value of 2, it will have a yellow-grey colour and a gravity scale of 2 (heavier)
                //gameObject.GetComponent<SpriteRenderer>().color = new Color(0.6226415f, 0.6097188f, 0.468f);
                gameObject.GetComponent<SpriteRenderer>().sprite = barrel2;
                rb.gravityScale = 2;
                break;
            case 3: //if it has a value of 3, it will have a yellowish colour and a gravity scale of 3 (heaviest)
                //gameObject.GetComponent<SpriteRenderer>().color = new Color(0.6226415f, 0.6097188f, 0.366f);
                gameObject.GetComponent<SpriteRenderer>().sprite = barrel3;
                rb.gravityScale = 3;
                break;
        }

    }
    // Update is called once per frame
    void FixedUpdate()
    {

    }

    void OnCollisionEnter2D(Collision2D collision) //if the scrap collides with the boat, it will print to the console.
                                                   //Then it will activate the spawner for new scrap, add score equal to its value to the scoreboard and delete itself
    {
        if(collision.gameObject.tag == "Boat") //if the object it collided with has the tag boat
        {
            print("collided");

            collision.gameObject.GetComponent<Spawner>().Spawn(); //gets the spawn function to activate in the object it collided with (boat)

            collision.gameObject.GetComponent<Score>().AddScore(value, 1); //adds a certain amount to the Addscore function in the object it collided with

            if(transform.parent != null) //if the player is holding the barrel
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
