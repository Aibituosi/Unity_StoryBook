using UnityEngine;
using DG.Tweening;
using System.Collections;

public class SpriteFadeController : MonoBehaviour
{
    [Header("Fade Settings")]
    public float fadeInDuration = 1f;
    public float fadeOutDuration = 1f;
    [SerializeField] private Ease fadeEase = Ease.InOutQuad;

    private SpriteRenderer spriteRenderer;
    private Tween currentFadeTween;

    void Awake()
    {
        // 自动获取SpriteRenderer组件
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer == null)
        {
            Debug.LogWarning($"SpriteRenderer not found on {gameObject.name}");
        }
    }

    /// <summary>
    /// 渐显效果
    /// </summary>
    /// <param name="duration">持续时间，如果为0则使用默认值</param>
    public void FadeIn(float duration = 0f)
    {
        SetAlphaImmediate(0);
        FadeTo(1f, duration > 0 ? duration : fadeInDuration);
    }

    /// <summary>
    /// 渐隐效果
    /// </summary>
    /// <param name="duration">持续时间，如果为0则使用默认值</param>
    public void FadeOut(float duration = 0f)
    {
        SetAlphaImmediate(1);
        FadeTo(0f, duration > 0 ? duration : fadeOutDuration);
    }

    /// <summary>
    /// 渐变到指定透明度
    /// </summary>
    /// <param name="targetAlpha">目标透明度 (0-1)</param>
    /// <param name="duration">持续时间</param>
    public void FadeTo(float targetAlpha, float duration)
    {
        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer is null!");
            return;
        }
        // 停止当前正在运行的渐变动画
        currentFadeTween?.Kill();
        
        GameManager.Instance.isFadeAnimation = true;

        currentFadeTween = spriteRenderer.DOFade(targetAlpha, duration)
            .SetEase(fadeEase)
            .OnKill(() => currentFadeTween = null).OnComplete(() =>
            {
                GameManager.Instance.isFadeAnimation = false;
            });
    }

    /// <summary>
    /// 闪烁效果
    /// </summary>
    /// <param name="blinkCount">闪烁次数</param>
    /// <param name="blinkDuration">单次闪烁持续时间</param>
    public void Blink(int blinkCount = 3, float blinkDuration = 0.5f)
    {
        if (spriteRenderer == null) return;
        
        currentFadeTween?.Kill();

        Sequence blinkSequence = DOTween.Sequence();
        
        for (int i = 0; i < blinkCount; i++)
        {
            blinkSequence.Append(spriteRenderer.DOFade(0f, blinkDuration / 2f));
            blinkSequence.Append(spriteRenderer.DOFade(1f, blinkDuration / 2f));
        }

        currentFadeTween = blinkSequence
            .SetEase(fadeEase)
            .OnKill(() => currentFadeTween = null);
    }

    /// <summary>
    /// 立即设置透明度（无动画）
    /// </summary>
    /// <param name="alpha">透明度值 (0-1)</param>
    public void SetAlphaImmediate(float alpha)
    {
        if (spriteRenderer == null) return;

        currentFadeTween?.Kill();
        
        Color color = spriteRenderer.color;
        color.a = Mathf.Clamp01(alpha);
        spriteRenderer.color = color;
    }

    /// <summary>
    /// 停止所有渐变动画
    /// </summary>
    public void StopAllFades()
    {
        currentFadeTween?.Kill();
        currentFadeTween = null;
    }

    /// <summary>
    /// 检查是否正在执行渐变动画
    /// </summary>
    public bool IsFading()
    {
        return currentFadeTween != null && currentFadeTween.IsActive();
    }

    /// <summary>
    /// 获取当前透明度
    /// </summary>
    public float GetCurrentAlpha()
    {
        return spriteRenderer != null ? spriteRenderer.color.a : 0f;
    }

    // 在组件被禁用或销毁时清理Tween
    void OnDisable()
    {
        currentFadeTween?.Kill();
    }

    void OnDestroy()
    {
        currentFadeTween?.Kill();
    }
}