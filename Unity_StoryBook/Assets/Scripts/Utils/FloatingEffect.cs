using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FloatingEffect : MonoBehaviour
{
    [Header("浮动参数")] 
    [Tooltip("基准浮动高度（从初始位置向上的幅度）")]
    public float floatAmplitude = 0.1f;
    
    [Tooltip("单程运动时间（秒）")]
    public float cycleDuration = 0.6f;
    
    [Header("循环控制")]
    public bool isLooping = true;
    
    [Header("缓动类型")]
    public Ease movementEase = Ease.InOutSine;

    private Vector3 _originalPosition;
    private Sequence _floatSequence;

    private void Start()
    {
        _originalPosition = transform.position;
        RecreateAnimation();
    }

    private void RecreateAnimation()
    {
        // 清理旧动画
        if (_floatSequence != null && _floatSequence.IsActive())
        {
            _floatSequence.Kill();
        }

        // 创建新动画序列
        _floatSequence = DOTween.Sequence();
        
        // 上浮阶段
        _floatSequence.Append(transform.DOMoveY(
                _originalPosition.y + floatAmplitude, 
                cycleDuration)
            .SetEase(movementEase));
        
        // 下沉阶段（返回原点）
        _floatSequence.Append(transform.DOMoveY(
                _originalPosition.y, 
                cycleDuration)
            .SetEase(movementEase));

        // 设置循环模式
        _floatSequence.SetLoops(isLooping ? -1 : 0);
    }

    // 运行时动态修改循环状态
    public void SetLooping(bool loopStatus)
    {
        if (isLooping != loopStatus)
        {
            isLooping = loopStatus;
            RecreateAnimation();
        }
    }

    private void OnDestroy()
    {
        _floatSequence?.Kill();
    }

    private void OnValidate()
    {
        // 编辑器实时预览修改
        if (Application.isPlaying && _floatSequence != null)
        {
            RecreateAnimation();
        }
    }
}