using UnityEngine;

public class Mines : MonoBehaviour
{
    public Animator anim;
    public GameObject Boat;
    public GameObject chains;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim.SetBool("shouldExplode", false);
        Boat = GameObject.FindWithTag("Boat");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if((collision.gameObject.tag == "scrap") || (collision.gameObject.tag == "ultimateScrap"))
        {    
            //Any item that isnt a tutorial item, kill it, and kill itself
            if (collision.gameObject.tag == "scrap")
            {
                Boat.GetComponent<Spawner>().Spawn();
            }

            Destroy(collision.gameObject);

            gameObject.GetComponent<CircleCollider2D>().enabled = false;
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
            chains.SetActive(false);


            int which = Random.Range(1, 4);
            anim.SetInteger("explosionNum", which);
            anim.SetBool("shouldExplode", true);
            

        }
        if(collision.gameObject.tag == "Player")
        {
            //Stun the player, kill itself
            collision.gameObject.GetComponent<PulseEffect>().setHighlight(true);

            gameObject.GetComponent<CircleCollider2D>().enabled = false;
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
            chains.SetActive(false);


            int which = Random.Range(1, 4);
            anim.SetInteger("explosionNum", which);
            anim.SetBool("shouldExplode", true);

        }

        if(collision.gameObject.tag == "tutorialItem")
        {
            //Kill itself
            gameObject.GetComponent<CircleCollider2D>().enabled = false;
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
            chains.SetActive(false);


            int which = Random.Range(1, 4);
            anim.SetInteger("explosionNum", which);
            anim.SetBool("shouldExplode", true);

        }
    }

}
