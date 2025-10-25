using UnityEngine;
using DG.Tweening;
using System;

public class SwingController2D : MonoBehaviour
{
    [Header("摇摆设置")]
    [SerializeField] private float swingAngle = 15f;        // 摇摆角度
    [SerializeField] private float swingDuration = 0.5f;    // 单次摇摆持续时间
    [SerializeField] private Ease swingEase = Ease.InOutSine; // 摇摆缓动类型
    
    [Header("自动控制")]
    [SerializeField] private bool autoStart = false;        // 是否自动开始
    [SerializeField] private float startDelay = 0f;         // 开始延迟

    private Tween swingTween;
    private Sequence swingSequence;
    private bool isSwinging = false;
    private Vector3 originalRotation;

    // 摇摆结束回调事件
    public event Action OnSwingComplete;

    void Start()
    {
        // 保存原始旋转
        originalRotation = transform.eulerAngles;
        
        // 如果设置为自动开始，则在延迟后开始摇摆
        if (autoStart)
        {
            if (startDelay > 0)
            {
                Invoke(nameof(StartSwing), startDelay);
            }
            else
            {
                StartSwing();
            }
        }
    }

    void OnDestroy()
    {
        // 清理Tween
        StopSwing();
    }

    /// <summary>
    /// 开始摇摆
    /// </summary>
    public void StartSwing()
    {
        if (isSwinging) return;

        isSwinging = true;
        
        // 创建摇摆序列
        swingSequence = DOTween.Sequence();
        
        // 左摇摆
        swingSequence.Append(transform.DORotate(
            originalRotation + new Vector3(0, 0, swingAngle), 
            swingDuration / 2f)
            .SetEase(swingEase));
        
        // 右摇摆
        swingSequence.Append(transform.DORotate(
            originalRotation + new Vector3(0, 0, -swingAngle), 
            swingDuration / 2f)
            .SetEase(swingEase));
        
        // 设置无限循环
        swingSequence.SetLoops(-1, LoopType.Yoyo);
        swingSequence.SetUpdate(UpdateType.Normal);
        
        // 播放
        swingSequence.Play();
    }

    /// <summary>
    /// 停止摇摆并还原位置
    /// </summary>
    public void StopSwing()
    {
        if (!isSwinging) return;

        isSwinging = false;
        
        // 停止序列
        if (swingSequence != null && swingSequence.IsActive())
        {
            swingSequence.Kill();
        }

        // 立即还原到原始旋转
        transform.DORotate(originalRotation, 0.1f)
            .SetEase(Ease.OutBack)
            .OnComplete(() => {
                // 触发完成回调
                OnSwingComplete?.Invoke();
            });
    }

    /// <summary>
    /// 停止摇摆并执行自定义回调
    /// </summary>
    /// <param name="onCompleteCallback">停止后要执行的回调函数</param>
    public void StopSwingWithCallback(Action onCompleteCallback)
    {
        if (!isSwinging) return;

        isSwinging = false;
        
        // 停止序列
        if (swingSequence != null && swingSequence.IsActive())
        {
            swingSequence.Kill();
        }

        // 立即还原到原始旋转
        transform.DORotate(originalRotation, 0.1f)
            .SetEase(Ease.OutBack)
            .OnComplete(() => {
                // 先触发事件回调
                OnSwingComplete?.Invoke();
                // 再触发自定义回调
                onCompleteCallback?.Invoke();
            });
    }

    /// <summary>
    /// 设置摇摆参数
    /// </summary>
    public void SetSwingParameters(float angle, float duration, Ease easeType = Ease.InOutSine)
    {
        swingAngle = angle;
        swingDuration = duration;
        swingEase = easeType;
    }

    /// <summary>
    /// 检查是否正在摇摆
    /// </summary>
    public bool IsSwinging()
    {
        return isSwinging;
    }

    /// <summary>
    /// 强制立即停止（无动画）
    /// </summary>
    public void StopImmediate()
    {
        isSwinging = false;
        
        if (swingSequence != null && swingSequence.IsActive())
        {
            swingSequence.Kill();
        }
        
        transform.eulerAngles = originalRotation;
        OnSwingComplete?.Invoke();
    }
}