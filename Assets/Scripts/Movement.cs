using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Movement : MonoBehaviour
{                                       //variables to be used
    private PlayerInputSystem playerInputSys;

    public Rigidbody2D rb;    
    public float movementSpeed = 8;
    public bool isBoosting = false;

    public float boostTime;
    public const float maxBoostTime = 3f;

    public ParticleSystem bubbles;

    public Image boostBar; //For the UI
    public static bool FreezePlayer = false;

    void Awake()
    {
        playerInputSys = new PlayerInputSystem(); //initialising the input system

    }
    void OnEnable()
    {
        playerInputSys.Enable(); //needed for the input system
    }
    void OnDisable()
    {
        playerInputSys.Disable(); //needed for the input system
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boostTime = maxBoostTime; //sets the boost time to 3 seconds
    }

    private void FixedUpdate()
    {
        boostBar.fillAmount = boostTime / maxBoostTime; //sets the fill amount for the bars
        


        Vector2 playerInput = playerInputSys.Player.Move.ReadValue<Vector2>();
        if (!Pause.IsPaused && !FreezePlayer)
        {
            rb.linearVelocity = playerInput * movementSpeed;

            if (playerInput.x != 0)
            {
                if (!bubbles.isPlaying)
                {
                    bubbles.Play();
                }
                if (playerInput.x < 0)
                {
                    transform.rotation = Quaternion.Euler(0f, 180f, 0f); //rotates the player left or right based on input
                }
                else if (playerInput.x > 0)
                {
                    transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                }
            }
            else
            {
                if (bubbles.isPlaying)
                {
                    bubbles.Stop();
                }
            }

            if (playerInputSys.Player.Sprint.IsPressed())
            {
                Boost();
            }
            else
            {
                movementSpeed = 8;
            }
            if (!playerInputSys.Player.Sprint.IsPressed() && boostTime < maxBoostTime) //slowly recharges the boost if the player is not pressing boost
            {
                boostTime += Time.fixedDeltaTime;
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    void Boost()
    {
        if (boostTime > 0f) //if the timer is not zero, double the movement speed
        {
            movementSpeed = 12f;
            boostTime -= Time.fixedDeltaTime;
        }

        if (boostTime <= 0f) //if the timer is 0 or less, set the movement speed to the default
        {
            movementSpeed = 8f;
        }
    }

    
}
