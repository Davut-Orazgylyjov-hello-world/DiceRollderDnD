using System;
using UnityEngine;

namespace DiceRollerDnD.Modifiers
{
    [Serializable]
    public struct Modifier
    {
        [field: SerializeField] public int ID { get; private set; }
        [field: SerializeField, Range(1, 10)] public int Value { get; private set; }
        [field: SerializeField] public string Label { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
    }
}