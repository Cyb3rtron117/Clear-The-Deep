using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Tutorial : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private List<bool> TutorialTriggers = new List<bool>(10);
    private int index = 0;

    private void Start()
    {
        anim = GetComponent<Animator>();
        index = 0;
    }
    private void indexNext()
    {
        TutorialTriggers[index] = true;
        index++;
        anim.SetInteger("TutorialStep", index);
    }
    public void MoveInput(InputAction.CallbackContext context)
    {
        if (!TutorialTriggers[0])
        {
            Vector2 playerInput = context.ReadValue<Vector2>();
            if (playerInput.sqrMagnitude > 0)
            {
                print("has moved");
                indexNext();
            }
        }
    }

    public void BoostInput(InputAction.CallbackContext context)
    {
        if (context.performed && !TutorialTriggers[1] && TutorialTriggers[0])
        {
            print("has boosted");
            indexNext();
        }
    }
    public void GrabInput(InputAction.CallbackContext context)
    {
        if (context.performed && !TutorialTriggers[3] && TutorialTriggers[2])
        {
            print("has grabbed");
            indexNext();
        }
    }

    public void Continue(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (!TutorialTriggers[2] && TutorialTriggers[1])
            {
                print("continued boost");
                indexNext();
            }
            else if (!TutorialTriggers[4] && TutorialTriggers[3])
            {
                print("continued grab");
                indexNext();
            }
            else if (!TutorialTriggers[5] && TutorialTriggers[4])
            {
                print("continued sonar");
                indexNext();
            }
            else if (!TutorialTriggers[7] && TutorialTriggers[6])
            {
                print("continued");
                indexNext();
            }
        }
    }
    public void BarrelCollected()
    {
        if (!TutorialTriggers[6] && TutorialTriggers[5])
        {
            print("barrel collected");
            indexNext();
        }
    }
    public void Skip(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            print("has skipped");
            indexNext();
        }
    }
}
