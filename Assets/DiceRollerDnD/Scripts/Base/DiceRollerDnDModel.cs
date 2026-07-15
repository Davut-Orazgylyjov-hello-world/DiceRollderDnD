using DG.Tweening;
using DiceRollerDnD.Modifiers;
using UnityEngine;

namespace DiceRollerDnD.Base
{
    public class DiceRollerDnDModel : MonoBehaviour
    {
        [SerializeField] private ModifiersSO modifiersSo;
        [SerializeField] private DiceView diceView;
        [SerializeField] private DiceRollerDnDView diceRollerView;
        [SerializeField] private ModifiersListView modifiersListView;

        private Tween _rollTween;
        private bool _isRolling;

        private int _needRoll;
        private void Start()
        {
            _needRoll = Random.Range(5, 25);
            diceRollerView.SetDifficultyInfo(_needRoll);
            modifiersListView.Init(modifiersSo.Modifiers);
        }

        private void OnEnable()
        {
            diceView.OnClick += OnDiceClicked;
        }

        private void OnDisable()
        {
            diceView.OnClick -= OnDiceClicked;
            _rollTween?.Kill();
        }

        private void OnDiceClicked()
        {
            if (_isRolling)
                return;

            RollDice();
        }

        private Sequence CreateRollAnimation(int finalValue)
        {
            Sequence sequence = DOTween.Sequence();

            const int changes = 35;

            int currentModifier = 0;

            for (int i = 0; i < changes; i++)
            {
                sequence.AppendCallback(() =>
                {
                    int value = Random.Range(1, 21);
                    diceView.SetValue(value + currentModifier);
                });

                sequence.AppendInterval(0.04f);
            }

            sequence.AppendCallback(() => { diceView.SetValue(finalValue); });

            sequence.AppendInterval(0.2f);


            for (int i = 0; i < modifiersSo.Modifiers.Count; i++)
            {
                Modifier modifier = modifiersSo.Modifiers[i];
                int index = i;

                sequence.AppendCallback(() =>
                {
                    currentModifier += modifier.Value;
                    diceView.SetValue(finalValue + currentModifier);

                    modifiersListView.PlayModifierAnimation(index);
                });

                sequence.AppendInterval(0.4f);
            }

            sequence.AppendCallback(() =>
            {
                int total = finalValue + currentModifier;

                Debug.Log($"Roll = {finalValue}");
                Debug.Log($"Modifier = {currentModifier}");
                Debug.Log($"Total = {total}");
                
                bool success = total >= _needRoll;

                diceRollerView.ShowResult(success, total, _needRoll);
            });

            return sequence;
        }

        private void RollDice()
        {
            _isRolling = true;

            int final = Dice.RollDie(Dice.DieType.D20);

            _rollTween = CreateRollAnimation(final)
                .OnComplete(() => _isRolling = false);
        }
    }
}