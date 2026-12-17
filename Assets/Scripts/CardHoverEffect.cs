using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace ArcaneTowers
{
    [RequireComponent(typeof(Button))]
    public class CardHoverEffect : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler
    {
        private RectTransform rect;
        private Button button;

        private Vector3 normalScale;
        private Vector2 normalPosition;

        private bool hovered;

        private Action enterAction;
        private Action exitAction;

        private float hoverScale = 1.15f;
        private float animationSpeed = 16f;

        private void Awake()
        {
            rect = GetComponent<RectTransform>();
            button = GetComponent<Button>();

            normalScale = rect.localScale;
            normalPosition = rect.anchoredPosition;

            var colors = button.colors;

            colors.highlightedColor =
                new Color32(255, 222, 161, 255);

            button.colors = colors;

            if (GetComponent<ButtonHoverSound>() == null)
            {
                gameObject.AddComponent<ButtonHoverSound>();
            }
        }

        public void Init(Action onEnter, Action onExit)
        {
            enterAction = onEnter;
            exitAction = onExit;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovered = true;

            enterAction?.Invoke();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovered = false;

            exitAction?.Invoke();
        }

        private void LateUpdate()
        {
            bool activeHover =
                hovered &&
                Time.timeScale > 0f &&
                GameManager.Instance != null &&
                GameManager.Instance.State != MatchState.Finished;

            float lift = Mathf.Min(
                8f,
                rect.rect.height * 0.15f *
                rect.pivot.y *
                Mathf.Abs(normalScale.y) * 0.8f);

            Vector3 targetScale = activeHover
                ? normalScale * hoverScale
                : normalScale;

            Vector2 targetPosition = activeHover
                ? normalPosition + Vector2.up * lift
                : normalPosition;

            float smooth = 1f -
                Mathf.Exp(-animationSpeed * Time.unscaledDeltaTime);

            rect.localScale = Vector3.Lerp(
                rect.localScale,
                targetScale,
                smooth);

            rect.anchoredPosition = Vector2.Lerp(
                rect.anchoredPosition,
                targetPosition,
                smooth);
        }

        private void OnDisable()
        {
            if (hovered)
                exitAction?.Invoke();

            hovered = false;

            if (rect != null)
            {
                rect.localScale = normalScale;
                rect.anchoredPosition = normalPosition;
            }
        }
    }
}