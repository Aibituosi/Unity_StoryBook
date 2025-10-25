using UnityEngine;
using DG.Tweening;

public class SpriteMover : MonoBehaviour
{
    [Header("移动设置")]
    public MoveDirection moveDirection = MoveDirection.Right;
    public float moveDistance = 2f;
    public float moveDuration = 1f;
    public bool isDone = false;
    
    [Header("移动类型")]
    public Ease easeType = Ease.OutQuad;
    public bool relativeMovement = true;
    public bool pingPong = false;
    public bool playOnStart = false;
    
    [Header("调试")]
    [SerializeField] private Vector3 originalPosition;
    [SerializeField] private bool isMoving = false;
    
    private SpriteRenderer spriteRenderer;
    private Sequence movementSequence;
    
    public enum MoveDirection
    {
        Up,
        Down,
        Left,
        Right
    }
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalPosition = transform.position;
        
        if (playOnStart)
        {
            StartMovement();
        }
    }
    
    void OnDestroy()
    {
        // 清理DOTween序列
        movementSequence?.Kill();
    }
    
    /// <summary>
    /// 开始移动
    /// </summary>
    public void StartMovement()
    {
        if (isMoving) return;
        
        movementSequence = DOTween.Sequence();
        Vector3 direction = GetDirectionVector(moveDirection);
        Vector3 targetPosition;
        
        if (relativeMovement)
        {
            targetPosition = transform.position + direction * moveDistance;
        }
        else
        {
            targetPosition = originalPosition + direction * moveDistance;
        }
        
        movementSequence.Append(transform.DOMove(targetPosition, moveDuration)
            .SetEase(easeType));
            
        if (pingPong)
        {
            movementSequence.Append(transform.DOMove(
                relativeMovement ? transform.position : originalPosition, 
                moveDuration).SetEase(easeType));
            movementSequence.SetLoops(-1, LoopType.Yoyo);
        }

        movementSequence.OnStart(() => isMoving = true)
            .OnKill(() =>
            {
                isMoving = false;
                isDone = true;
            });
    }
    
    /// <summary>
    /// 停止移动
    /// </summary>
    public void StopMovement()
    {
        movementSequence?.Kill();
        isMoving = false;
    }
    
    /// <summary>
    /// 立即移动到目标位置
    /// </summary>
    public void MoveImmediate()
    {
        Vector3 direction = GetDirectionVector(moveDirection);
        Vector3 targetPosition;
        
        if (relativeMovement)
        {
            targetPosition = transform.position + direction * moveDistance;
        }
        else
        {
            targetPosition = originalPosition + direction * moveDistance;
        }
        
        transform.position = targetPosition;
    }
    
    /// <summary>
    /// 重置到原始位置
    /// </summary>
    public void ResetPosition()
    {
        StopMovement();
        transform.position = originalPosition;
    }
    
    /// <summary>
    /// 设置新的移动参数
    /// </summary>
    public void SetMovementParameters(MoveDirection direction, float distance, float duration)
    {
        moveDirection = direction;
        moveDistance = distance;
        moveDuration = duration;
    }
    
    /// <summary>
    /// 根据枚举获取方向向量
    /// </summary>
    private Vector3 GetDirectionVector(MoveDirection direction)
    {
        switch (direction)
        {
            case MoveDirection.Up:
                return Vector3.up;
            case MoveDirection.Down:
                return Vector3.down;
            case MoveDirection.Left:
                return Vector3.left;
            case MoveDirection.Right:
                return Vector3.right;
            default:
                return Vector3.right;
        }
    }
}