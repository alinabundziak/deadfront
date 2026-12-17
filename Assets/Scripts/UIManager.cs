using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcaneTowers
{
    public class UIManager : MonoBehaviour
    {
        [Serializable]
        public class CardSlot
        {
            public Button button;
            public Image icon;
            public TMP_Text costText;
            public GameObject selectedFrame;
        }

        [Header("Systems")]
        [SerializeField] private CardSystem playerCards;
        [SerializeField] private PlayerInputController input;

        [Header("HUD")]
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text countdownText;
        [SerializeField] private TMP_Text energyText;
        [SerializeField] private Image energyFill;

        [SerializeField]
        private CardSlot[] slots =
            new CardSlot[DeckManager.HandSize];

        [SerializeField] private Image nextCardIcon;

        [Header("Card Information")]
        [SerializeField] private Sprite cardInfoFrame;

        [Header("Result")]
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private TMP_Text resultTitle;
        [SerializeField] private TMP_Text resultReason;
        [SerializeField] private Button restartButton;

        private CardInfoPanel infoPanel;
        private MatchStatistics statistics;

        private int hoveredIndex = -1;

        private void Start()
        {
            var gm = GameManager.Instance;

            statistics = gameObject.AddComponent<MatchStatistics>();

            statistics.Initialize(
                resultPanel,
                resultTitle,
                resultReason,
                restartButton);

            gm.TimerChanged += OnTimer;
            gm.CountdownTick += OnCountdown;
            gm.MatchEnded += OnMatchEnded;

            playerCards.Energy.Changed += OnEnergy;
            playerCards.Deck.HandChanged += RefreshHand;

            input.SelectionChanged += OnSelection;

            var canvas = GetComponentInParent<Canvas>();

            Transform panelParent = canvas != null
                ? canvas.rootCanvas.transform
                : transform;

            infoPanel = CardInfoPanel.Create(
                panelParent,
                timerText.font,
                cardInfoFrame);

            Canvas.ForceUpdateCanvases();

            for (int i = 0; i < slots.Length; i++)
            {
                int index = i;

                slots[i].button.onClick.AddListener(() =>
                {
                    AudioManager.Play("ButtonClick", 0.6f);
                    input.SelectCard(index);
                });

                var hover = slots[i].button
                    .GetComponent<CardHoverEffect>();

                if (hover == null)
                {
                    hover = slots[i].button.gameObject
                        .AddComponent<CardHoverEffect>();
                }

                hover.Init(
                    () => OnCardHover(index),
                    () => OnCardExit(index));
            }

            restartButton.onClick.AddListener(() =>
            {
                AudioManager.Play("ButtonClick");
                gm.Restart();
            });

            resultPanel.SetActive(false);

            RefreshHand();
            OnEnergy(playerCards.Energy.Current);
            OnTimer(gm.TimeLeft);
            OnSelection(-1);
        }

        private void OnCardHover(int index)
        {
            hoveredIndex = index;

            var card =
                playerCards.Deck.GetHandCard(index);

            if (infoPanel != null)
                infoPanel.Show(card);
        }

        private void OnCardExit(int index)
        {
            if (hoveredIndex != index)
                return;

            hoveredIndex = -1;

            if (infoPanel != null)
                infoPanel.Hide();
        }

        private void OnTimer(float t)
        {
            int s = Mathf.CeilToInt(t);

            timerText.text =
                $"{s / 60}:{s % 60:00}";

            timerText.color = s <= 60
                ? new Color(1f, 0.35f, 0.3f)
                : Color.white;
        }

        private void OnCountdown(int s)
        {
            countdownText.gameObject.SetActive(true);

            countdownText.text = s > 0
                ? s.ToString()
                : "FIGHT!";

            if (s == 0)
                Invoke(nameof(HideCountdown), 0.8f);
        }

        private void HideCountdown()
        {
            countdownText.gameObject.SetActive(false);
        }

        private void OnEnergy(float value)
        {
            energyText.text =
                Mathf.FloorToInt(value).ToString();

            energyFill.fillAmount =
                value / playerCards.Energy.Max;

            RefreshAffordability();
        }

        private void RefreshHand()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                var card =
                    playerCards.Deck.GetHandCard(i);

                slots[i].icon.sprite =
                    card != null ? card.icon : null;

                slots[i].costText.text =
                    card != null ? card.cost.ToString() : "";

                slots[i].icon.enabled = card != null;
            }

            var next = playerCards.Deck.NextCard;

            nextCardIcon.sprite =
                next != null ? next.icon : null;

            nextCardIcon.enabled = next != null;

            RefreshAffordability();

            if (hoveredIndex >= 0 &&
                hoveredIndex < slots.Length &&
                infoPanel != null)
            {
                infoPanel.Show(
                    playerCards.Deck.GetHandCard(hoveredIndex));
            }
        }

        private void RefreshAffordability()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                var card =
                    playerCards.Deck.GetHandCard(i);

                bool ok =
                    card != null &&
                    playerCards.Energy.CanAfford(card.cost);

                slots[i].icon.color = ok
                    ? Color.white
                    : new Color(0.45f, 0.45f, 0.45f);
            }
        }

        private void OnSelection(int index)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].selectedFrame.SetActive(i == index);
            }
        }

        private void OnMatchEnded(
            MatchResult result,
            string reason)
        {
            hoveredIndex = -1;

            if (infoPanel != null)
                infoPanel.Hide();

            resultPanel.SetActive(true);

            resultTitle.text =
                result == MatchResult.Victory ? "VICTORY" :
                result == MatchResult.Defeat ? "DEFEAT" :
                "DRAW";

            resultReason.text = reason;
            if (statistics != null)
                statistics.Show(result);

        }

        private void OnDestroy()
        {
            var gm = GameManager.Instance;

            if (gm != null)
            {
                gm.TimerChanged -= OnTimer;
                gm.CountdownTick -= OnCountdown;
                gm.MatchEnded -= OnMatchEnded;
            }

            if (playerCards != null)
            {
                if (playerCards.Energy != null)
                    playerCards.Energy.Changed -= OnEnergy;

                if (playerCards.Deck != null)
                    playerCards.Deck.HandChanged -= RefreshHand;
            }

            if (input != null)
                input.SelectionChanged -= OnSelection;
        }
    }
}