using UnityEngine;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    private PlayerInputSystem playerInputSys;

    public static bool IsPaused = false;

    public GameObject pauseMenuUI;
    public GameObject Player;

    private Vector2 gravValue;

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
        gravValue = Physics2D.gravity;
        IsPaused = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(playerInputSys.Player.Pause.WasPressedThisFrame())
        {
            if(!IsPaused)
            {
                print("paused");
                PauseGame();
            }
            else
            {
                print("resume");
                ResumeGame();
            }
        }
        
    }

    public void PauseGame()
    {
        pauseMenuUI.SetActive(true);
        Physics2D.gravity = Vector2.zero;
        IsPaused = true;
    }

    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false);
        Physics2D.gravity = gravValue;
        IsPaused = false;

    }

    public void HideMenu()
    {
        Physics2D.gravity = gravValue;
        pauseMenuUI.SetActive(false);
    }
}
