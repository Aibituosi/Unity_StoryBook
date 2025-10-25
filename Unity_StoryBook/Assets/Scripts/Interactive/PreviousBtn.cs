using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PreviousBtn : MonoBehaviour
{
    
    public Sprite activeSprite;
    
    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;
    // Start is called before the first frame update
    void Start()
    {
        boxCollider  = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider.enabled = false;
    }

    public void Activate()
    {
        spriteRenderer.sprite = activeSprite;
        spriteRenderer.flipX = true;
        boxCollider.enabled = true;
    }
}
