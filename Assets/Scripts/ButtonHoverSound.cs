using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace ArcaneTowers
{
    [RequireComponent(typeof(Button))]
    public class ButtonHoverSound : MonoBehaviour,
        IPointerEnterHandler
    {
        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (button != null && button.IsInteractable())
            {
                AudioManager.Play("ButtonHover", 0.3f);
            }
        }
    }
}