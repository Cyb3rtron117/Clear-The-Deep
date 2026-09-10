using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Grabbing : MonoBehaviour
{
    public GameObject grabbedObj = null;
    public GameObject holdPos;
    public BoxCollider2D holdCollider;
    [SerializeField] private Transform detectObj;

    [SerializeField] private float maxHoldTime = 6f;
    [SerializeField] private float heldTime;

    [SerializeField] private LayerMask detectLayer;

    public Image holdBar; //For the UI

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        heldTime = maxHoldTime;
        holdCollider.enabled = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        holdBar.fillAmount = heldTime / maxHoldTime;

        if (grabbedObj != null)
        {
            if (grabbedObj.transform.parent != holdPos.transform)
            {
                grabbedObj.transform.SetParent(holdPos.transform);
                grabbedObj.transform.localScale = Vector3.one;
                grabbedObj.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
                holdCollider.enabled = true;

            }
            grabbedObj.transform.localPosition = Vector3.zero;
            if (!Pause.IsPaused)
            {
                if (heldTime > 0)
                {
                    heldTime -= Time.fixedDeltaTime;
                }
                else
                {
                    ReleaseItem(false);
                }
            }
        }
        
    }
    public void GrabInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            grabbedObj = GetClosestCollider((detectObj.localScale.x / 2));
        }
        if (context.canceled)
        {
            if (grabbedObj != null && !Pause.IsPaused)
            {
                ReleaseItem(false);
            }
        }
    }
    public GameObject GetClosestCollider(float radius)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(detectObj.position, radius, detectLayer);
        GameObject closest = null;
        float minSqrDistance = Mathf.Infinity;

        foreach (Collider2D col in colliders)
        {
            // Calculate squared distance to the collider's position
            float sqrDistance = (col.transform.position - detectObj.position).sqrMagnitude;
            if (sqrDistance < minSqrDistance)
            {
                minSqrDistance = sqrDistance;
                closest = col.gameObject;
            }
        }
        return closest;
    }

    public void ReleaseItem(bool delete)
    {
        holdCollider.enabled = false;
        grabbedObj.transform.SetParent(null);
        grabbedObj.transform.localScale = Vector3.one;
        grabbedObj.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;        
        heldTime = maxHoldTime;
        if (delete)
        {
            Destroy(grabbedObj);
        }
        grabbedObj = null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(detectObj.position, (detectObj.localScale.x / 2));
        Gizmos.color = Color.purple;
    }
}
