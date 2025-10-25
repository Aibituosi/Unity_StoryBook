using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class UIDropZone : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("事件配置")]
    public UnityEvent<DraggableObject> onDropSuccess; // 成功放置时的回调
    
    [Header("区域设置")]
    public string[] acceptedTags = { "Untagged" }; // 接受的物体标签
    
    private bool m_IsPointerOver = false;
    
    // 当鼠标/指针进入UI区域
    public void OnPointerEnter(PointerEventData eventData)
    {
        m_IsPointerOver = true;
        
        // 通知管理器指针进入该区域
        if (UIDragManager.Instance.IsDragging)
        {
            UIDragManager.Instance.SetCurrentDropZone(this);
        }
    }
    
    // 当鼠标/指针离开UI区域
    public void OnPointerExit(PointerEventData eventData)
    {
        m_IsPointerOver = false;
        
        // 通知管理器指针离开该区域
        if (UIDragManager.Instance.IsDragging)
        {
            UIDragManager.Instance.ClearCurrentDropZone(this);
        }
    }
    
    // 检查是否接受该物体
    public bool AcceptsObject(DraggableObject draggable)
    {
        // 检查标签
        foreach (string tag in acceptedTags)
        {
            if (draggable.gameObject.CompareTag(tag))
                return true;
        }
        return false;
    }
    
    // 处理放置物体
    public void HandleDrop(DraggableObject draggable)
    {
        // 触发成功放置事件
        onDropSuccess?.Invoke(draggable);
        
        
        Debug.Log("拖拽到UI");
    
        draggable.isGet = true;
        draggable.gameObject.GetComponent<SpriteRenderer>().enabled = false;
        draggable.gameObject.GetComponent<BoxCollider2D>().enabled = false;
       
      
        // 可以在这里添加其他逻辑，比如将物体设为UI的子级
        // draggable.transform.SetParent(transform);
        // 或者调整位置
        // draggable.transform.position = transform.position;
    }
    
    void OnDisable()
    {
        // 如果UI被禁用，重置状态
        if (m_IsPointerOver)
        {
            m_IsPointerOver = false;
            if (UIDragManager.Instance != null && UIDragManager.Instance.IsDragging)
            {
                UIDragManager.Instance.ClearCurrentDropZone(this);
            }
        }
    }
}