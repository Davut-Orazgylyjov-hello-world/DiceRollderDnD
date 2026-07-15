using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DiceRollerDnD.Base
{
    public class DiceView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private TMP_Text resultInfo;

        public event Action OnClick;

        public void SetValue(int value)
        {
            resultInfo.text = value.ToString();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            OnClick?.Invoke();
        }
    }
}