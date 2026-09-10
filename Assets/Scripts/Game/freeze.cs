using UnityEngine;
using UnityEngine.InputSystem;

public class freeze : MonoBehaviour
{
    public void Freeze(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Time.timeScale = Time.timeScale == 0 ? 1 : 0;
        }
    }
}
