using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
using UnityEngine.InputSystem;

public class Tutorialitem : MonoBehaviour
{
    private GameObject Player;
    public int value;

    public GameObject myText;

    public float TextOffset = 1.4f;
    public int barrelAmt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        Vector3 place = new Vector3(transform.position.x, transform.position.y + TextOffset, transform.position.z);

        myText.transform.position = place;
    }

     void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Boat")
        {
            print("collided");            

            collision.gameObject.GetComponent<Score>().AddScore(value, barrelAmt);
            myText.SetActive(false);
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
