using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Movement : MonoBehaviour
{

    public Rigidbody2D rb;    
    public float movementSpeed = 8;
    public bool isBoosting = false;

    public float boostTime;
    public const float maxBoostTime = 3f;

    public ParticleSystem bubbles;

    public Image boostBar; //For the UI
    [SerializeField] public static bool FreezePlayer = false;

    private Vector2 playerInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boostTime = maxBoostTime; //sets the boost time to 3 seconds
    }

    private void FixedUpdate()
    {
        boostBar.fillAmount = boostTime / maxBoostTime; //sets the fill amount for the bars

        Move();
    }
    private void Move()
    {
        if (!Pause.IsPaused && !FreezePlayer)
        {
            rb.linearVelocity = playerInput * movementSpeed;
            //BOOSTING
            if (!isBoosting && boostTime < maxBoostTime) //slowly recharges the boost if the player is not pressing boost
            {
                boostTime += Time.fixedDeltaTime;
            }
            if (boostTime > 0f && isBoosting)
            {
                movementSpeed = 12f;
                boostTime -= Time.fixedDeltaTime;
            }
            else //if the timer is 0 or less, set the movement speed to the default
            {
                movementSpeed = 8f;
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
    public void MoveInput(InputAction.CallbackContext context)
    {
        playerInput = context.ReadValue<Vector2>();
        if (playerInput.sqrMagnitude > 0)
        {
            if (!Pause.IsPaused && !FreezePlayer)
            {
                //Particle system
                if(bubbles.emission.rateOverTime.constant != 20)
                {
                    var bubbleEmission = bubbles.emission;
                    bubbleEmission.rateOverTime = 20;
                }
                //Rotation
                if (playerInput.x < 0)
                {
                    transform.rotation = Quaternion.Euler(0f, 180f, 0f); //rotates the player left or right based on input
                }
                else if (playerInput.x > 0)
                {
                    transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                }
            }
        }
        else
        {
            //Particle system
            if (bubbles.emission.rateOverTime.constant == 20)
            {
                var bubbleEmission = bubbles.emission;
                bubbleEmission.rateOverTime = 0;
            }
            rb.linearVelocity = Vector2.zero;
        }
    }
    public void BoostInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (!Pause.IsPaused && !FreezePlayer)
            {
                isBoosting = true;
            }
        }
        if (context.canceled)
        {
            isBoosting = false;
        }
    }
}
