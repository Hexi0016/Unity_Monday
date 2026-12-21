using DG.Tweening;
using UnityEngine;

public sealed class CardSlotTween : MonoBehaviour
{
    [Header("卡片順序（左、中、右）")]
    [SerializeField] private Transform[] cardSlots = new Transform[3];

    [Header("縮放設定")]
    [SerializeField] private Vector3 startScale = Vector3.zero;
    [SerializeField] private Vector3 endScale = Vector3.one;
    [SerializeField, Min(0.01f)] private float duration = 0.5f;
    [SerializeField, Min(0f)] private float interval = 0.2f;
    [SerializeField] private Ease ease = Ease.OutBack;

    private Sequence cardSequence;

    private void OnEnable()
    {
        cardSequence?.Kill();
        if (cardSlots == null || cardSlots.Length == 0)
            return;

        int validCardCount = 0;

        foreach (Transform card in cardSlots)
        {
            if (card == null)
                continue;

            card.localScale = startScale;
            validCardCount++;
        }

        if (validCardCount == 0)
            return;

        cardSequence = DOTween.Sequence();

        int playedCardCount = 0;

        foreach (Transform card in cardSlots)
        {
            if (card == null)
                continue;

            cardSequence.Append(
                card.DOScale(endScale, duration)
                    .SetEase(ease)
            );

            playedCardCount++;

            if (playedCardCount < validCardCount)
                cardSequence.AppendInterval(interval);
        }
    }

    private void OnDisable()
    {
        cardSequence?.Kill();
    }
}
