using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ArcaneTowers
{
    public class MatchStatistics : MonoBehaviour
    {
        public static MatchStatistics Instance
        {
            get;
            private set;
        }

        private class TeamStatistics
        {
            public int unitsSpawned;
            public int unitsDestroyed;
            public int buildingsDestroyed;
            public int energySpent;
            public int spellsCast;

            public float damageDealt;
            public float healingDone;
        }

        private readonly TeamStatistics player =
            new TeamStatistics();

        private readonly TeamStatistics ai =
            new TeamStatistics();

        private float startingTime;

        private GameObject resultPanel;
        private TMP_Text resultTitle;
        private TMP_Text resultReason;
        private Button restartButton;

        private TMP_FontAsset font;

        private RectTransform table;

        private readonly Color gold =
            new Color32(221, 186, 125, 255);

        private readonly Color blue =
            new Color32(128, 186, 241, 255);

        private readonly Color red =
            new Color32(222, 119, 112, 255);

        private void Awake()
        {
            Instance = this;
        }

        public void Initialize(
            GameObject panel,
            TMP_Text title,
            TMP_Text reason,
            Button restart)
        {
            resultPanel = panel;
            resultTitle = title;
            resultReason = reason;
            restartButton = restart;

            font = title.font;

            startingTime =
                GameManager.Instance.TimeLeft;
        }

        private TeamStatistics GetStats(Team team)
        {
            return team == Team.Player
                ? player
                : ai;
        }

        private static bool IsPlaying()
        {
            return Instance != null &&
                   GameManager.Instance != null &&
                   GameManager.Instance.State ==
                   MatchState.Playing;
        }

        public static void RecordCard(
            Team team,
            CardData card)
        {
            if (!IsPlaying() || card == null)
                return;

            var data = Instance.GetStats(team);

            data.energySpent += card.cost;

            if (card.type == CardType.Unit &&
                card.unit != null)
            {
                data.unitsSpawned += card.unit.spawnCount;
            }
            else if (card.type == CardType.Spell)
            {
                data.spellsCast++;
            }
        }

        public static void RecordDamage(
            Damageable target,
            float damage)
        {
            if (!IsPlaying() ||
                target == null ||
                damage <= 0f)
                return;

            var attacker = Instance.GetStats(
                target.Team.Opposite());

            attacker.damageDealt += damage;

            if (target.IsDead)
            {
                if (target.Layer == UnitLayer.Building)
                    attacker.buildingsDestroyed++;
                else
                    attacker.unitsDestroyed++;
            }
        }

        public static void RecordHealing(
            Team team,
            float amount)
        {
            if (!IsPlaying() || amount <= 0f)
                return;

            Instance.GetStats(team).healingDone += amount;
        }

        private string T(string en, string uk)
        {
            return LocalizationManager.Language == 1
                ? uk
                : en;
        }

        public void Show(MatchResult result)
        {
            if (resultPanel == null || table != null)
                return;

            Fit(resultPanel.transform,
                0.22f, 0.13f,
                0.78f, 0.87f);

            Fit(resultTitle.transform,
                0.05f, 0.85f,
                0.95f, 0.97f);

            resultTitle.fontSize = 64f;

            resultTitle.color =
                result == MatchResult.Victory
                    ? new Color32(130, 215, 157, 255)
                    : result == MatchResult.Defeat
                        ? red
                        : gold;

            Fit(resultReason.transform,
                0.05f, 0.76f,
                0.95f, 0.85f);

            resultReason.fontSize = 28f;

            resultReason.enableAutoSizing = true;
            resultReason.fontSizeMin = 18f;
            resultReason.fontSizeMax = 28f;

            float elapsed =
                startingTime - GameManager.Instance.TimeLeft;

            int seconds = Mathf.Max(
                0, Mathf.CeilToInt(elapsed));

            CreateText(
                resultPanel.transform,
                "Match Duration",
                T("TIME PLAYED", "ТРИВАЛІСТЬ МАТЧУ") +
                $"  {seconds / 60:00}:{seconds % 60:00}",
                28,
                gold,
                0.1f, 0.69f,
                0.9f, 0.76f);

            var tableObject = new GameObject(
                "Statistics Table",
                typeof(RectTransform));

            tableObject.transform.SetParent(
                resultPanel.transform, false);

            table = tableObject
                .GetComponent<RectTransform>();

            Fit(table, 0.06f, 0.21f, 0.94f, 0.67f);

            CreateHeader();

            AddRow(
                1,
                T("Units deployed", "Викликано юнітів"),
                player.unitsSpawned,
                ai.unitsSpawned);

            AddRow(
                2,
                T("Units defeated", "Знищено юнітів"),
                player.unitsDestroyed,
                ai.unitsDestroyed);

            AddRow(
                3,
                T("Buildings destroyed", "Знищено споруд"),
                player.buildingsDestroyed,
                ai.buildingsDestroyed);

            AddRow(
                4,
                T("Damage dealt", "Завдано шкоди"),
                player.damageDealt,
                ai.damageDealt);

            AddRow(
                5,
                T("Healing done", "Відновлено HP"),
                player.healingDone,
                ai.healingDone);

            AddRow(
                6,
                T("Energy spent", "Витрачено енергії"),
                player.energySpent,
                ai.energySpent);

            AddRow(
                7,
                T("Spells cast", "Застосовано заклинань"),
                player.spellsCast,
                ai.spellsCast);

            if (restartButton != null)
            {
                Fit(restartButton.transform,
                    0.08f, 0.06f,
                    0.47f, 0.17f);

                var returnButton =
                    restartButton.transform.parent
                        .Find("Return To Menu");

                if (returnButton != null)
                {
                    Fit(returnButton,
                        0.53f, 0.06f,
                        0.92f, 0.17f);
                }
            }
        }

        private void CreateHeader()
        {
            CreateText(
                table,
                "Player Header",
                T("YOU", "ВИ"),
                32,
                blue,
                0.01f, 0.875f,
                0.25f, 1f);

            CreateText(
                table,
                "Stats Header",
                T("STATISTICS", "СТАТИСТИКА"),
                26,
                gold,
                0.26f, 0.875f,
                0.74f, 1f);

            CreateText(
                table,
                "AI Header",
                T("AI", "ШІ"),
                32,
                red,
                0.75f, 0.875f,
                0.99f, 1f);
        }

        private void AddRow(
            int index,
            string label,
            float playerValue,
            float aiValue)
        {
            float y2 = 1f - index / 8f;

            float y1 = y2 - 1f / 8f;

            var row = new GameObject(
                "Statistics Row " + index,
                typeof(RectTransform),
                typeof(Image));

            row.transform.SetParent(table, false);

            Fit(row.transform,
                0f, y1, 1f, y2);

            var background = row.GetComponent<Image>();

            background.color = index % 2 == 0
                ? new Color32(38, 44, 48, 255)
                : new Color32(30, 35, 40, 255);

            background.raycastTarget = false;

            CreateText(
                row.transform,
                "Player Value",
                playerValue.ToString("0"),
                29,
                blue,
                0.01f, 0f,
                0.25f, 1f);

            CreateText(
                row.transform,
                "Label",
                label,
                25,
                Color.white,
                0.26f, 0f,
                0.74f, 1f);

            CreateText(
                row.transform,
                "AI Value",
                aiValue.ToString("0"),
                29,
                red,
                0.75f, 0f,
                0.99f, 1f);
        }

        private TMP_Text CreateText(
            Transform parent,
            string name,
            string value,
            float size,
            Color color,
            float x1, float y1,
            float x2, float y2)
        {
            var obj = new GameObject(
                name,
                typeof(RectTransform),
                typeof(TextMeshProUGUI));

            obj.transform.SetParent(parent, false);

            Fit(obj.transform,
                x1, y1, x2, y2);

            var text =
                obj.GetComponent<TextMeshProUGUI>();

            if (font != null)
                text.font = font;

            text.text = value;
            text.fontSize = size;
            text.fontStyle = FontStyles.Bold;
            text.color = color;

            text.enableAutoSizing = true;
            text.fontSizeMin = 16f;
            text.fontSizeMax = size;

            text.alignment =
                TextAlignmentOptions.Center;

            text.raycastTarget = false;

            return text;
        }

        private static void Fit(
            Transform target,
            float x1, float y1,
            float x2, float y2)
        {
            var rect =
                target.GetComponent<RectTransform>();

            rect.anchorMin = new Vector2(x1, y1);
            rect.anchorMax = new Vector2(x2, y2);

            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}