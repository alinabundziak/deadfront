using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace ArcaneTowers
{
    public class PlayerInputController : MonoBehaviour
    {
        [SerializeField] private CardSystem playerCards;
        [SerializeField] private Camera cam;

        public int SelectedIndex { get; private set; } = -1;

        public event Action<int> SelectionChanged;

        private readonly List<RaycastResult> uiHits =
            new List<RaycastResult>();

        private void Awake()
        {
            if (cam == null)
                cam = Camera.main;
        }

        private void Update()
        {
            if (GameManager.Instance == null ||
                GameManager.Instance.State != MatchState.Playing ||
                Time.timeScale == 0f)
                return;

            for (int i = 0; i < DeckManager.HandSize; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    SelectCard(i);
                }
            }

            if (Input.GetMouseButtonDown(1))
            {
                SelectCard(-1);
            }

            if (SelectedIndex >= 0 &&
                Input.GetMouseButtonDown(0) &&
                !IsPointerOverInteractiveUI())
            {
                Vector2 world =
                    cam.ScreenToWorldPoint(Input.mousePosition);

                if (playerCards.TryPlayCard(
                    SelectedIndex, world))
                {
                    SelectCard(-1);
                }
            }
        }

        private bool IsPointerOverInteractiveUI()
        {
            if (EventSystem.current == null)
                return false;

            var pointer = new PointerEventData(
                EventSystem.current);

            pointer.position = Input.mousePosition;

            uiHits.Clear();

            EventSystem.current.RaycastAll(
                pointer, uiHits);

            foreach (var hit in uiHits)
            {
                if (hit.gameObject.GetComponentInParent<Selectable>()
                    != null)
                {
                    return true;
                }
            }

            return false;
        }

        public void SelectCard(int index)
        {
            SelectedIndex =
                index == SelectedIndex ? -1 : index;

            SelectionChanged?.Invoke(SelectedIndex);
        }
    }
}