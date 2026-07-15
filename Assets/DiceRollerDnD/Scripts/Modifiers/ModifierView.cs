using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceRollerDnD.Modifiers
{
    public class ModifierView : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private Image image;
        [SerializeField] private TMP_Text value;

        [SerializeField] private float moveUp = 25f;
        [SerializeField] private float duration = 0.18f;

        private RectTransform _rect;

        private void Awake()
        {
            _rect = (RectTransform)transform;
        }

        public void Init(Modifier modifier)
        {
            label.SetText(modifier.Label);
            image.sprite = modifier.Icon;
            value.SetText($"+{modifier.Value}");
        }

        public Tween PlayAnimation()
        {
            _rect.DOKill();

            Vector2 startPos = _rect.anchoredPosition;

            Sequence sequence = DOTween.Sequence();

            sequence.Append(_rect.DOAnchorPosY(startPos.y + moveUp, duration)
                .SetEase(Ease.OutQuad));

            sequence.Join(_rect.DOScale(1.15f, duration)
                .SetEase(Ease.OutQuad));

            sequence.Append(_rect.DOAnchorPosY(startPos.y, duration)
                .SetEase(Ease.InQuad));

            sequence.Join(_rect.DOScale(1f, duration)
                .SetEase(Ease.InQuad));

            return sequence;
        }
    }
}