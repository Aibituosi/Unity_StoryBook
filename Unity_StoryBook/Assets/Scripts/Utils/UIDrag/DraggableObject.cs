// 修改后的 DraggableObject 脚本 - 更可靠的版本
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Collider2D))]
public class DraggableObject : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    
    public ItemName   itemName;
    public bool isGet;
    
    private Vector3 m_OriginalPosition;
    private Transform m_OriginalParent;
    private Camera m_MainCamera;
    private Collider2D m_Collider;
    private CanvasGroup m_CanvasGroup;
    
    [Header("拖拽设置")]
    public bool returnToOrigin = false;
    public float dragZPosition = 0f; // 专门控制拖拽时的Z轴位置
    
    void Start()
    {
        m_MainCamera = Camera.main;
        m_Collider = GetComponent<Collider2D>();
        
        // 添加CanvasGroup用于更好的拖拽体验
        m_CanvasGroup = GetComponent<CanvasGroup>();
        if (m_CanvasGroup == null)
        {
            m_CanvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }
    
    private void OnEnable()
    {
        EventHandler.BeforeSceneUnloadEvent += BeforeSceneUnloadEvent;
        EventHandler.AfterSceneLoadedEvent += AfterSceneLoad;
    }

 
    private void OnDisable()
    {
        EventHandler.BeforeSceneUnloadEvent -= BeforeSceneUnloadEvent;
        EventHandler.AfterSceneLoadedEvent -= AfterSceneLoad;
    }
    
    private void BeforeSceneUnloadEvent()
    {
        
    }


    private void AfterSceneLoad()
    {
        if (isGet)
        {
            Debug.Log("isget " + isGet);
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
            gameObject.GetComponent<BoxCollider2D>().enabled = false;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        m_OriginalPosition = transform.position;
        m_OriginalParent = transform.parent;
        
        // 使用CanvasGroup来改善拖拽体验
        if (m_CanvasGroup != null)
        {
            m_CanvasGroup.alpha = 0.6f;
            m_CanvasGroup.blocksRaycasts = false;
        }
        
        // 关闭碰撞体
        if (m_Collider != null)
            m_Collider.enabled = false;
        
        UIDragManager.Instance.StartDrag(this);
        
        Debug.Log("开始拖拽: " + gameObject.name);
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        // 方法1: 使用RectTransform（如果是UI元素）
        if (TryGetComponent<RectTransform>(out RectTransform rectTransform))
        {
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                rectTransform, 
                eventData.position, 
                eventData.pressEventCamera, 
                out Vector3 worldPoint))
            {
                // 保持原有的Z坐标或者使用指定的dragZPosition
                // worldPoint.z = (dragZPosition != 0) ? dragZPosition : transform.position.z;
                worldPoint.z = 0;
                transform.position = worldPoint;
            }
        }
        // 方法2: 对于普通的2D Sprite
        else
        {
            Vector3 screenPoint = eventData.position;
            
            // 重要：设置合适的Z轴距离
            if (m_MainCamera.orthographic)
            {
                // 正交相机：Z轴位置不重要，但需要保持一致
                screenPoint.z = transform.position.z;
            }
            else
            {
                // 透视相机：需要计算正确的Z轴距离
                screenPoint.z = Mathf.Abs(m_MainCamera.transform.position.z - transform.position.z);
            }
            
            Vector3 worldPosition = m_MainCamera.ScreenToWorldPoint(screenPoint);
            worldPosition.z = 0;
            transform.position = worldPosition;
            
            // Debug.Log($"屏幕坐标: {eventData.position}, 世界坐标: {worldPosition}");
        }
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        // 恢复CanvasGroup设置
        if (m_CanvasGroup != null)
        {
            m_CanvasGroup.alpha = 1f;
            m_CanvasGroup.blocksRaycasts = true;
        }
        
        // 重新启用碰撞体
        if (m_Collider != null)
            m_Collider.enabled = true;
        
        bool droppedOnUI = UIDragManager.Instance.CheckDrop(this);
        
        if (!droppedOnUI && returnToOrigin)
        {
            transform.position = m_OriginalPosition;
            transform.parent = m_OriginalParent;
        }
        
        UIDragManager.Instance.EndDrag();
        Debug.Log("结束拖拽");
    }
}