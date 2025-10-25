using UnityEngine;

public class UIDragManager : MonoBehaviour
{
    private static UIDragManager s_Instance;
    public static UIDragManager Instance => s_Instance;
    
    private DraggableObject m_CurrentDraggedObject;
    private UIDropZone m_CurrentDropZone;
    
    public bool IsDragging => m_CurrentDraggedObject != null;
    public DraggableObject CurrentDraggedObject => m_CurrentDraggedObject;
    
    void Awake()
    {
        // 单例模式
        if (s_Instance != null && s_Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        s_Instance = this;
        DontDestroyOnLoad(gameObject); // 如果需要跨场景使用
    }
    
    public void StartDrag(DraggableObject draggable)
    {
        m_CurrentDraggedObject = draggable;
        m_CurrentDropZone = null;
    }
    
    public void SetCurrentDropZone(UIDropZone dropZone)
    {
        m_CurrentDropZone = dropZone;
    }
    
    public void ClearCurrentDropZone(UIDropZone dropZone)
    {
        if (m_CurrentDropZone == dropZone)
        {
            m_CurrentDropZone = null;
        }
    }
    
    public bool CheckDrop(DraggableObject draggable)
    {
        if (m_CurrentDropZone != null && m_CurrentDropZone.AcceptsObject(draggable))
        {
            // 成功放置在接收区域
            m_CurrentDropZone.HandleDrop(draggable);
            m_CurrentDropZone = null;
            return true;
        }
        
        return false;
    }
    
    public void EndDrag()
    {
        m_CurrentDraggedObject = null;
        m_CurrentDropZone = null;
    }
}