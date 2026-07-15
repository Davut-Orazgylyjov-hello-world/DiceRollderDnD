using System.Collections.Generic;
using UnityEngine;

namespace DiceRollerDnD.Modifiers
{
    [CreateAssetMenu(menuName="ScriptableObject/ModifiersData")]
    public class ModifiersSO : ScriptableObject
    {
        [field: SerializeField] public List<Modifier> Modifiers { get; private set; }
    }
}