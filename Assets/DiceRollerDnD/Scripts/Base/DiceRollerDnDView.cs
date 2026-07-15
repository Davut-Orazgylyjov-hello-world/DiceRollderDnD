using DG.Tweening;
using TMPro;
using UnityEngine;

namespace DiceRollerDnD.Base
{
    public class DiceRollerDnDView : MonoBehaviour
    {
        [SerializeField] private TMP_Text difficultyClassInfo;
        [SerializeField] private TMP_Text whatCheckInfo;
        [SerializeField] private TMP_Text whatDoInfo;
        [SerializeField] private TMP_Text resultRoll;

        [Header("Colors")]
        [SerializeField] private Color successColor = Color.green;
        [SerializeField] private Color failColor = Color.red;
        [SerializeField] private Color defaultColor = Color.white;

        private Tween _animation;

        public void SetDifficultyInfo(int value)
        {
            difficultyClassInfo.SetText(value.ToString());
        }
        
        public void ShowResult(bool success, int total, int dc)
        {
            _animation?.Kill();

            resultRoll.DOKill();
            resultRoll.transform.DOKill();

            resultRoll.text = success
                ? $"УСПЕХ\n{total}/{dc}"
                : $"ПРОВАЛ\n{total}/{dc}";

            resultRoll.color = success ? successColor : failColor;
            resultRoll.alpha = 0f;

            resultRoll.transform.localScale = Vector3.one * 0.6f;

            _animation = DOTween.Sequence()
                .Append(resultRoll.DOFade(1f, 0.2f))
                .Join(resultRoll.transform
                    .DOScale(1.2f, 0.25f)
                    .SetEase(Ease.OutBack))
                .Append(resultRoll.transform
                    .DOScale(1f, 0.15f)
                    .SetEase(Ease.OutQuad))
                .Append(resultRoll.transform
                    .DOPunchScale(Vector3.one * 0.15f, 0.2f));
        }
    }
}