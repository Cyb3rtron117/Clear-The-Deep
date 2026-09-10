using UnityEngine;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    [SerializeField] public static bool IsPaused = false;

    public GameObject pauseMenuUI;
    public GameObject Player;

    private Vector2 gravValue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gravValue = Physics2D.gravity;
        IsPaused = false;
    }
    public void PauseInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            IsPaused = !IsPaused;
            switch(IsPaused)
            {
                case true:
                    PauseGame();
                    break;

                case false:
                    ResumeGame();
                    break;
            }
        }
    }
    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false);
        Physics2D.gravity = gravValue;
    }
    private void PauseGame()
    {
        pauseMenuUI.SetActive(true);
        Physics2D.gravity = Vector2.zero;
    }

    public void HideMenu()
    {
        Physics2D.gravity = gravValue;
        pauseMenuUI.SetActive(false);
    }
}
