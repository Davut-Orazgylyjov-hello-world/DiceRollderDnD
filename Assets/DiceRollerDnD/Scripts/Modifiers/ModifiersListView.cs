using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace DiceRollerDnD.Modifiers
{
    public class ModifiersListView : MonoBehaviour
    {
        [SerializeField] private ModifierView modifierViewPrefab;

        private readonly List<ModifierView> _views = new();

        public void Init(IEnumerable<Modifier> modifiers)
        {
            Clear();

            foreach (var modifier in modifiers)
            {
                ModifierView view = Instantiate(modifierViewPrefab, transform);
                view.Init(modifier);

                _views.Add(view);
            }
        }

        public Tween PlayModifierAnimation(int index)
        {
            if (index < 0 || index >= _views.Count)
                return null;

            return _views[index].PlayAnimation();
        }

        private void Clear()
        {
            _views.Clear();

            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Destroy(transform.GetChild(i).gameObject);
            }
        }
    }
}