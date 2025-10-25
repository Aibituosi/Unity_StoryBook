
using UnityEngine;
using UnityEngine.Events;

public class FourWayDraggable2D : MonoBehaviour
{
     [Header("拖动设置")]
    public float dragThreshold = 0.5f; // 触发拖动的最小距离
    public bool lockYPosition = true; // 锁定Y轴位置
    public bool lockXPosition = false; // 锁定X轴位置
    public float movementSmoothing = 5f; // 移动平滑度
    public bool isDone;
    
    [Header("拖动方向限制")]
    public DragDirection allowedDirection = DragDirection.Both; // 允许的拖动方向
    public bool strictDirection = true; // 严格模式：不允许反向拖动
    
    [Header("拖动轴模式")]
    public DragAxis dragAxis = DragAxis.Horizontal; // 默认水平拖动
    
    [Header("边界限制")]
    public bool enableBoundaries = false;
    public float leftBoundary = -5f;
    public float rightBoundary = 5f;
    public float bottomBoundary = -5f;
    public float topBoundary = 5f;

    public bool isSelf;
    
    [Header("事件")]
    public UnityEvent onDragStart; // 拖动开始事件
    public UnityEvent onDragComplete; // 拖动达到阈值事件
    public UnityEvent onDragEnd; // 拖动结束事件
    public UnityEvent onInvalidDirection; // 无效方向拖动事件
    
    
    // 状态变量
    private bool isDragging = false;
    private bool dragTriggered = false;
    private Vector3 mouseStartPosition;
    private Vector3 objectStartPosition;
    private float currentDragDistance = 0f;
    private DragDirection currentDragDirection = DragDirection.None;
    
    // 组件引用
    private Collider2D objectCollider;
    
    // 方向枚举
    public enum DragDirection
    {
        Both,   // 两个方向都可以
        Left,   // 只能向左
        Right,  // 只能向右
        Up,     // 只能向上
        Down,   // 只能向下
        None    // 无方向（用于状态）
    }
    
    // 拖动轴枚举
    public enum DragAxis
    {
        Horizontal, // 水平拖动
        Vertical,   // 垂直拖动
        Both        // 自由拖动
    }
    
    void Start()
    {
        objectCollider = GetComponent<Collider2D>();
        if (objectCollider == null)
        {
            Debug.LogWarning("OneWayDraggableObject2D: 建议为物体添加Collider2D组件以便精确检测");
        }
    }
    
    void Update()
    {
        HandleMouseInput();
        
        // 如果正在拖动，更新物体位置
        if (isDragging)
        {
            UpdateObjectPosition();
        }
    }
    
    private void OnEnable()
    {
        EventHandler.AfterSceneLoadedEvent += AfterSceneLoad;
    }

    private void OnDisable()
    {
        EventHandler.AfterSceneLoadedEvent -= AfterSceneLoad;
    }

    private void AfterSceneLoad()
    {
        if (isDone)
        {
            if (isSelf)
            {
                
            }
            else
            {
                GetComponent<SpriteRenderer>().enabled = false;
                GetComponent<BoxCollider2D>().enabled = false;
            }
          
        }
       
    }
    
    void HandleMouseInput()
    {
        // 鼠标按下时开始检测
        if (Input.GetMouseButtonDown(0))
        {
            if (!IsMouseOverObject())
                return;
                
            StartDrag();
        }
        
        // 鼠标释放时结束拖动
        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            EndDrag();
        }
    }
    
    void StartDrag()
    {
        mouseStartPosition = GetMouseWorldPosition();
        objectStartPosition = transform.position;
        isDragging = true;
        dragTriggered = false;
        currentDragDistance = 0f;
        currentDragDirection = DragDirection.None;
        
        onDragStart?.Invoke();
        Debug.Log("开始拖动物体");
    }
    
    void UpdateObjectPosition()
    {
        Vector3 currentMousePos = GetMouseWorldPosition();
        
        // 根据拖动轴模式计算移动量
        Vector3 dragDelta = Vector3.zero;
        
        switch (dragAxis)
        {
            case DragAxis.Horizontal:
                dragDelta.x = currentMousePos.x - mouseStartPosition.x;
                break;
            case DragAxis.Vertical:
                dragDelta.y = currentMousePos.y - mouseStartPosition.y;
                break;
            case DragAxis.Both:
                dragDelta.x = currentMousePos.x - mouseStartPosition.x;
                dragDelta.y = currentMousePos.y - mouseStartPosition.y;
                break;
        }
        
        // 检测当前拖动方向
        DragDirection detectedDirection = GetDragDirection(dragDelta);
        
        // 检查方向是否允许
        if (!IsDirectionAllowed(detectedDirection))
        {
            // 如果不允许且是严格模式，阻止拖动并触发事件
            if (strictDirection && detectedDirection != DragDirection.None)
            {
                if (currentDragDirection == DragDirection.None)
                {
                    onInvalidDirection?.Invoke();
                    Debug.Log("不允许向此方向拖动: " + detectedDirection);
                }
                return; // 阻止移动
            }
        }
        else
        {
            // 更新当前有效拖动方向
            if (detectedDirection != DragDirection.None)
            {
                currentDragDirection = detectedDirection;
            }
        }
        
        // 计算目标位置
        Vector3 targetPosition = objectStartPosition + dragDelta;
        
        // 锁定轴位置
        if (lockXPosition)
        {
            targetPosition.x = objectStartPosition.x;
        }
        if (lockYPosition)
        {
            targetPosition.y = objectStartPosition.y;
        }
        
        // 应用边界限制
        if (enableBoundaries)
        {
            switch (dragAxis)
            {
                case DragAxis.Horizontal:
                    targetPosition.x = Mathf.Clamp(targetPosition.x, leftBoundary, rightBoundary);
                    break;
                case DragAxis.Vertical:
                    targetPosition.y = Mathf.Clamp(targetPosition.y, bottomBoundary, topBoundary);
                    break;
                case DragAxis.Both:
                    targetPosition.x = Mathf.Clamp(targetPosition.x, leftBoundary, rightBoundary);
                    targetPosition.y = Mathf.Clamp(targetPosition.y, bottomBoundary, topBoundary);
                    break;
            }
        }
        
        // 平滑移动物体
        if (movementSmoothing > 0)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, movementSmoothing * Time.deltaTime);
        }
        else
        {
            transform.position = targetPosition;
        }
        
        // 更新拖动距离（只计算有效方向的距离）
        currentDragDistance = GetDragDistance(dragDelta);
        
        // 检查是否达到拖动阈值
        if (currentDragDistance >= dragThreshold && !dragTriggered)
        {
            dragTriggered = true;
            onDragComplete?.Invoke();
            
            if (isSelf)
            {
                
            }
            else
            {
                GetComponent<SpriteRenderer>().enabled = false;
                GetComponent<BoxCollider2D>().enabled = false;
            }
            isDone = true;
            
            
            Debug.Log($"拖动达到阈值: {currentDragDistance:F2}, 方向: {currentDragDirection}");
        }
    }
    
    void EndDrag()
    {
        onDragEnd?.Invoke();
        Debug.Log($"拖动结束 - 总距离: {currentDragDistance:F2}, 方向: {currentDragDirection}");
        
        isDragging = false;
    }
    
    /// <summary>
    /// 根据移动量获取拖动方向
    /// </summary>
    DragDirection GetDragDirection(Vector3 dragDelta)
    {
        // 根据拖动轴模式判断主要移动方向
        switch (dragAxis)
        {
            case DragAxis.Horizontal:
                if (Mathf.Abs(dragDelta.x) < 0.01f)
                    return DragDirection.None;
                return dragDelta.x > 0 ? DragDirection.Right : DragDirection.Left;
                
            case DragAxis.Vertical:
                if (Mathf.Abs(dragDelta.y) < 0.01f)
                    return DragDirection.None;
                return dragDelta.y > 0 ? DragDirection.Up : DragDirection.Down;
                
            case DragAxis.Both:
                // 在自由模式下，返回移动量较大的方向
                if (Mathf.Abs(dragDelta.x) < 0.01f && Mathf.Abs(dragDelta.y) < 0.01f)
                    return DragDirection.None;
                    
                if (Mathf.Abs(dragDelta.x) > Mathf.Abs(dragDelta.y))
                    return dragDelta.x > 0 ? DragDirection.Right : DragDirection.Left;
                else
                    return dragDelta.y > 0 ? DragDirection.Up : DragDirection.Down;
        }
        
        return DragDirection.None;
    }
    
    /// <summary>
    /// 计算拖动距离
    /// </summary>
    float GetDragDistance(Vector3 dragDelta)
    {
        switch (dragAxis)
        {
            case DragAxis.Horizontal:
                return Mathf.Abs(dragDelta.x);
            case DragAxis.Vertical:
                return Mathf.Abs(dragDelta.y);
            case DragAxis.Both:
                return dragDelta.magnitude;
        }
        return 0f;
    }
    
    /// <summary>
    /// 检查方向是否被允许
    /// </summary>
    bool IsDirectionAllowed(DragDirection direction)
    {
        if (direction == DragDirection.None)
            return true; // 无方向移动总是允许
            
        // 如果设置为Both，则所有方向都允许
        if (allowedDirection == DragDirection.Both)
            return true;
            
        // 检查特定方向是否匹配
        return allowedDirection == direction;
    }
    
    /// <summary>
    /// 获取鼠标在世界空间中的位置（2D）
    /// </summary>
    Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -Camera.main.transform.position.z;
        return Camera.main.ScreenToWorldPoint(mousePos);
    }
    
    /// <summary>
    /// 检测鼠标是否在物体上
    /// </summary>
    bool IsMouseOverObject()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);
        
        if (hit.collider != null)
        {
            return hit.collider.gameObject == gameObject;
        }
        
        return false;
    }
    
    // ========== 公共方法 ==========
    
    /// <summary>
    /// 设置允许的拖动方向
    /// </summary>
    public void SetAllowedDirection(DragDirection direction)
    {
        allowedDirection = direction;
        Debug.Log($"设置允许拖动方向: {direction}");
    }
    
    /// <summary>
    /// 设置严格模式
    /// </summary>
    public void SetStrictDirection(bool strict)
    {
        strictDirection = strict;
    }
    
    /// <summary>
    /// 设置拖动边界（水平）
    /// </summary>
    public void SetHorizontalBoundaries(float left, float right)
    {
        leftBoundary = left;
        rightBoundary = right;
        enableBoundaries = true;
    }
    
    /// <summary>
    /// 设置拖动边界（垂直）
    /// </summary>
    public void SetVerticalBoundaries(float bottom, float top)
    {
        bottomBoundary = bottom;
        topBoundary = top;
        enableBoundaries = true;
    }
    
    /// <summary>
    /// 设置拖动轴模式
    /// </summary>
    public void SetDragAxis(DragAxis axis)
    {
        dragAxis = axis;
    }
    
    /// <summary>
    /// 启用/禁用边界限制
    /// </summary>
    public void EnableBoundaries(bool enable)
    {
        enableBoundaries = enable;
    }
    
    /// <summary>
    /// 获取当前拖动状态
    /// </summary>
    public bool IsDragging() => isDragging;
    
    /// <summary>
    /// 获取当前拖动距离
    /// </summary>
    public float GetCurrentDragDistance() => currentDragDistance;
    
    /// <summary>
    /// 获取当前拖动方向
    /// </summary>
    public DragDirection GetCurrentDragDirection() => currentDragDirection;
    
    /// <summary>
    /// 获取拖动进度（0-1）
    /// </summary>
    public float GetDragProgress() => Mathf.Clamp01(currentDragDistance / dragThreshold);
    
    /// <summary>
    /// 立即停止拖动
    /// </summary>
    public void StopDragging()
    {
        if (isDragging)
        {
            EndDrag();
        }
    }
    
    /// <summary>
    /// 重置物体位置到起始点
    /// </summary>
    public void ResetPosition()
    {
        transform.position = objectStartPosition;
        currentDragDistance = 0f;
        currentDragDirection = DragDirection.None;
    }
}
