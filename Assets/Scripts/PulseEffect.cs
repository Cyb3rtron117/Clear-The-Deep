using UnityEngine;

public class PulseEffect : MonoBehaviour
{
    public Color highlight_color;
    private bool is_highlighted = false;
    private Material material;
    public float pulseTime = 3f;
    public Rigidbody2D rb;

    void Start()
    {
        material = GetComponent<Renderer>().material;
    }

    public void setHighlight(bool set_highlight)
    {
        is_highlighted = set_highlight;

        if (set_highlight)
        {
            Movement.FreezePlayer = true;
            rb.linearVelocity = Vector3.zero;
        }

        if (!set_highlight)
        {
            material.color = Color.white;
            Movement.FreezePlayer = false;
            pulseTime = 3f;
        }
    }

    void FixedUpdate()
    {
        if (is_highlighted && !Pause.IsPaused)
        {
            var ratio = Mathf.Abs(Mathf.Sin(Time.time * 4f));
            material.color = Color.Lerp(Color.white, highlight_color, ratio);
            pulseTime -= Time.fixedDeltaTime;

            if(pulseTime <= 0.00f)
            {
                setHighlight(false);
            }
        }
    }
}
