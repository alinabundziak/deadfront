using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcaneTowers
{
    public class CardInfoPanel : MonoBehaviour
    {
        private RectTransform rect;
        private CanvasGroup group;

        private Image portrait;

        private TMP_Text title;
        private TMP_Text subtitle;
        private TMP_Text cost;
        private TMP_Text description;
        private TMP_Text stats;

        private CardData currentCard;

        private int lastLanguage = -1;

        private readonly Color gold =
            new Color32(221, 186, 125, 255);

        private readonly Color light =
            new Color32(225, 220, 210, 255);

        public static CardInfoPanel Create(
            Transform parent,
            TMP_FontAsset font,
            Sprite frame)
        {
            var obj = new GameObject(
                "Card Information Panel",
                typeof(RectTransform),
                typeof(CanvasGroup));

            obj.transform.SetParent(parent, false);

            var panel = obj.AddComponent<CardInfoPanel>();

            panel.Build(font, frame);

            return panel;
        }

        private void Build(
            TMP_FontAsset font,
            Sprite frame)
        {
            rect = GetComponent<RectTransform>();

            Fit(rect,
                0.73f, 0.20f,
                0.95f, 0.80f);

            group = GetComponent<CanvasGroup>();

            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;

            var background = CreateImage(
                transform,
                "Border",
                new Color32(117, 94, 61, 255),
                0, 0, 1, 1);

            CreateImage(
                background.transform,
                "Dark Background",
                new Color32(24, 29, 34, 250),
                0.012f, 0.008f,
                0.988f, 0.992f);

            if (frame != null)
            {
                var decoration = CreateImage(
                    transform,
                    "Metal Frame",
                    Color.white,
                    0, 0, 1, 1);

                decoration.sprite = frame;
            }

            title = CreateText(
                "Title",
                font,
                40,
                gold,
                TextAlignmentOptions.Center,
                0.07f, 0.86f,
                0.93f, 0.96f);

            portrait = CreateImage(
                transform,
                "Portrait",
                Color.white,
                0.09f, 0.61f,
                0.45f, 0.84f);

            portrait.preserveAspect = true;

            subtitle = CreateText(
                "Subtitle",
                font,
                26,
                light,
                TextAlignmentOptions.Center,
                0.48f, 0.72f,
                0.93f, 0.84f);

            cost = CreateText(
                "Cost",
                font,
                30,
                new Color32(184, 125, 255, 255),
                TextAlignmentOptions.Center,
                0.48f, 0.61f,
                0.93f, 0.72f);

            CreateImage(
                transform,
                "Top Divider",
                gold,
                0.08f, 0.59f,
                0.92f, 0.594f);

            description = CreateText(
                "Description",
                font,
                25,
                light,
                TextAlignmentOptions.Center,
                0.08f, 0.43f,
                0.92f, 0.57f);

            CreateImage(
                transform,
                "Bottom Divider",
                gold,
                0.08f, 0.41f,
                0.92f, 0.414f);

            stats = CreateText(
                "Statistics",
                font,
                26,
                light,
                TextAlignmentOptions.TopLeft,
                0.10f, 0.07f,
                0.90f, 0.39f);

            rect.anchoredPosition =
                new Vector2(35f, 0f);
        }

        public void Show(CardData card)
        {
            currentCard = card;

            if (card == null)
                return;

            RefreshInformation();
        }

        public void Hide()
        {
            currentCard = null;
        }

        private void Update()
        {
            bool visible =
                currentCard != null &&
                Time.timeScale > 0f &&
                GameManager.Instance != null &&
                GameManager.Instance.State != MatchState.Finished;

            if (visible &&
                lastLanguage != LocalizationManager.Language)
            {
                RefreshInformation();
            }

            float smooth = 1f -
                Mathf.Exp(-12f * Time.unscaledDeltaTime);

            group.alpha = Mathf.Lerp(
                group.alpha,
                visible ? 1f : 0f,
                smooth);

            rect.anchoredPosition = Vector2.Lerp(
                rect.anchoredPosition,
                visible
                    ? Vector2.zero
                    : new Vector2(35f, 0f),
                smooth);
        }

        private string T(string en, string uk)
        {
            return LocalizationManager.Language == 1
                ? uk
                : en;
        }

        private void RefreshInformation()
        {
            if (currentCard == null)
                return;

            lastLanguage = LocalizationManager.Language;

            portrait.sprite = currentCard.icon;
            portrait.enabled = currentCard.icon != null;

            cost.text =
                currentCard.cost + " " +
                T("Energy", "енергії");

            if (currentCard.type == CardType.Unit &&
                currentCard.unit != null)
            {
                ShowUnit(currentCard.unit);
            }
            else
            {
                ShowSpell(currentCard);
            }
        }

        private void ShowUnit(UnitData data)
        {
            string name = data.name.ToLowerInvariant();

            string unitName = data.displayName;

            string info = T(
                "A combat unit used to attack enemy forces.",
                "Бойова одиниця для атаки ворожих сил.");

            if (name.Contains("soldier") ||
                name.Contains("warrior"))
            {
                unitName = T("WARRIOR", "ВОЇН");

                info = T(
                    "A resilient melee fighter, effective against ground units and buildings.",
                    "Витривалий боєць ближнього бою. Ефективний проти наземних військ і споруд.");
            }
            else if (name.Contains("shooter") ||
                     name.Contains("archer"))
            {
                unitName = T("ARCHER", "ЛУЧНИК");

                info = T(
                    "A ranged fighter that supports allies from a safe distance.",
                    "Боєць дальнього бою, який підтримує союзників із безпечної відстані.");
            }
            else if (name.Contains("mutant") ||
                     name.Contains("golem"))
            {
                unitName = T("GOLEM", "ГОЛЕМ");

                info = T(
                    "A slow but powerful tank designed to destroy enemy buildings.",
                    "Повільний, але витривалий танк, призначений для руйнування ворожих споруд.");
            }
            else if (name.Contains("drone"))
            {
                unitName = T("DRONE", "ДРОН");

                info = T(
                    "An aerial combat unit that flies over ground obstacles.",
                    "Повітряна бойова одиниця, яка пролітає над наземними перешкодами.");
            }

            title.text = unitName;

            subtitle.text = data.layer == UnitLayer.Air
                ? T("Air unit", "Повітряний юніт")
                : T("Ground unit", "Наземний юніт");

            description.text = info;

            var targets = new List<string>();

            if (data.canTarget.Allows(UnitLayer.Ground))
                targets.Add(T("Ground", "Наземні"));

            if (data.canTarget.Allows(UnitLayer.Air))
                targets.Add(T("Air", "Повітряні"));

            if (data.canTarget.Allows(UnitLayer.Building))
                targets.Add(T("Buildings", "Споруди"));

            stats.text =
                T("Health", "Здоров'я") +
                $": {data.maxHP:0.##}\n" +

                T("Damage", "Шкода") +
                $": {data.damage:0.##}\n" +

                T("Attack interval", "Інтервал атаки") +
                $": {data.attackCooldown:0.##} " +
                T("s", "с") + "\n" +

                T("Movement speed", "Швидкість руху") +
                $": {data.moveSpeed:0.##}\n" +

                T("Attack range", "Дальність атаки") +
                $": {data.attackRange:0.##}\n" +

                T("Targets", "Цілі") +
                ": " + string.Join(", ", targets);
        }

        private void ShowSpell(CardData card)
        {
            subtitle.text =
                T("Spell", "Заклинання");

            if (card.spellKind == SpellKind.Damage)
            {
                title.text =
                    T("FIREBALL", "ВОГНЯНА КУЛЯ");

                description.text = T(
                    "An explosive spell that deals area damage to enemy targets.",
                    "Вибухове заклинання, яке завдає шкоди ворожим цілям у зоні дії.");

                stats.text =
                    T("Damage", "Шкода") +
                    $": {card.amount:0.##}\n" +

                    T("Radius", "Радіус") +
                    $": {card.radius:0.##}\n" +

                    T("Building damage", "Шкода спорудам") +
                    $": {card.amount * card.buildingDamageMultiplier:0.##}\n" +

                    T("Impact delay", "Затримка вибуху") +
                    $": {card.impactDelay:0.##} " +
                    T("s", "с");
            }
            else
            {
                title.text =
                    T("HEAL", "ЛІКУВАННЯ");

                description.text = T(
                    "Restores the health of friendly units within its area.",
                    "Відновлює здоров'я дружніх бойових одиниць у зоні дії.");

                stats.text =
                    T("Healing per second", "Лікування за секунду") +
                    $": {card.amount:0.##}\n" +

                    T("Radius", "Радіус") +
                    $": {card.radius:0.##}\n" +

                    T("Duration", "Тривалість") +
                    $": {card.duration:0.##} " +
                    T("s", "с");
            }
        }

        private Image CreateImage(
            Transform parent,
            string name,
            Color color,
            float x1, float y1,
            float x2, float y2)
        {
            var obj = new GameObject(
                name,
                typeof(RectTransform),
                typeof(Image));

            obj.transform.SetParent(parent, false);

            Fit(obj.GetComponent<RectTransform>(),
                x1, y1, x2, y2);

            var image = obj.GetComponent<Image>();

            image.color = color;
            image.raycastTarget = false;

            return image;
        }

        private TMP_Text CreateText(
            string name,
            TMP_FontAsset font,
            float size,
            Color color,
            TextAlignmentOptions alignment,
            float x1, float y1,
            float x2, float y2)
        {
            var obj = new GameObject(
                name,
                typeof(RectTransform),
                typeof(TextMeshProUGUI));

            obj.transform.SetParent(transform, false);

            Fit(obj.GetComponent<RectTransform>(),
                x1, y1, x2, y2);

            var text = obj.GetComponent<TextMeshProUGUI>();

            text.font = font != null
                ? font
                : TMP_Settings.defaultFontAsset;

            text.fontSize = size;
            text.enableAutoSizing = true;
            text.fontSizeMin = 16f;
            text.fontSizeMax = size;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;

            return text;
        }

        private static void Fit(
            RectTransform target,
            float x1, float y1,
            float x2, float y2)
        {
            target.anchorMin = new Vector2(x1, y1);
            target.anchorMax = new Vector2(x2, y2);

            target.offsetMin = Vector2.zero;
            target.offsetMax = Vector2.zero;
        }
    }
}