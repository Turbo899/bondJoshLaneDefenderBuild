using UnityEngine;

public class BlastController : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.spriteRenderer = GetComponent<SpriteRenderer>();
        this.spriteRenderer.enabled = false;
    }

    public void BlastAppear()
    {
        this.spriteRenderer.enabled = true;
    }

    public void BlastDisappear()
    {
        this.spriteRenderer.enabled = false;
    }
}