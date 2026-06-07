using UnityEngine;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    private PlayerInputSystem playerInputSys;

    public static bool IsPaused = false;

    public GameObject pauseMenuUI;
    public GameObject Player;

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
        
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInputSys.Player.Pause.WasPressedThisFrame())
        {
            if(IsPaused == false)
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
        Time.timeScale = 0f;
        IsPaused = true;
        Player.GetComponent<Movement>().enabled = false;
    }

    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        IsPaused = false;
        Player.GetComponent<Movement>().enabled = true;
    }

    public void HideMenu()
    {
        Time.timeScale = 1f;
        pauseMenuUI.SetActive(false);
    }
}
