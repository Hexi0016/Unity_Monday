using DG.Tweening;
using UnityEngine;

public sealed class ScaleTween : MonoBehaviour
{
    [Header("縮放設定")]
    [SerializeField] private Vector3 startScale = Vector3.zero;
    [SerializeField] private Vector3 endScale = Vector3.one;
    [SerializeField, Min(0.01f)] private float duration = 0.5f;
    [SerializeField] private Ease ease = Ease.OutBack;

    private Tween scaleTween;

    private void Start()
    {
        transform.localScale = startScale;
        scaleTween = transform.DOScale(endScale, duration)
            .SetEase(ease);
    }

    private void OnDestroy()
    {
        scaleTween?.Kill();
    }
}
