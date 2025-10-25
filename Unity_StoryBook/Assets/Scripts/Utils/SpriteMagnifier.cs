using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteMagnifier : MonoBehaviour
{
    public float magnificationFactor = 1.2f; //放大倍数
    public float hoverDistance = 10f; //鼠标悬停距离

    private SpriteRenderer spriteRenderer;
    private Vector3 originalScale;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScale = spriteRenderer.transform.localScale;
    }

    private void Update()
    {
        // 获取鼠标位置并将其转换为世界坐标
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        // 计算sprite到鼠标位置的距离
        float distanceToMouse = Vector3.Distance(mousePosition, transform.position);


        // 获取鼠标点击的屏幕位置
        Vector3 mouseScreenPosition = Input.mousePosition;

        // 将屏幕位置转换为世界位置
        Ray ray = Camera.main.ScreenPointToRay(mouseScreenPosition);
        RaycastHit2D hit = Physics2D.Raycast(ray.origin, Vector2.zero);

        if (hit.collider != null && hit.collider.gameObject.name == gameObject.name)
        {
            // 如果鼠标位置接近sprite并且鼠标悬停，放大sprite
            if (distanceToMouse < hoverDistance && Input.GetMouseButton(0))
            {
                hit.collider.gameObject.transform.localScale = originalScale * magnificationFactor;

                //spriteRenderer.transform.localScale = originalScale * magnificationFactor;
            }
            else
            {
                spriteRenderer.transform.localScale = originalScale;
            }
        }
    }
}