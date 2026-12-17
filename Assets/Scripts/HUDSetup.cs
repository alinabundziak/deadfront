using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace ArcaneTowers
{
    public class HUDSetup : MonoBehaviour
    {
        [SerializeField] private TMP_Text playerHP;
        [SerializeField] private TMP_Text enemyHP;

        private void Update()
        {
            var arena = ArenaLayout.Instance;
            if (arena == null) return;

            if (playerHP != null)
                playerHP.text = GetHP(Team.Player);

            if (enemyHP != null)
            {
                var enemy = System.Enum.GetValues(typeof(Team))
                    .Cast<Team>()
                    .First(t => t != Team.Player);

                enemyHP.text = GetHP(enemy);
            }
        }

        private string GetHP(Team team)
        {
            var fortress = ArenaLayout.Instance.GetFortress(team);

            if (fortress == null) return "0 HP";

            var hp = fortress.GetComponent<Damageable>();

            if (hp == null) return "0 HP";

            return Mathf.CeilToInt(hp.CurrentHP)
                + " / " +
                Mathf.CeilToInt(hp.MaxHP)
                + " HP";
        }

#if UNITY_EDITOR

        private static readonly Color Dark =
            new Color32(23, 28, 34, 255);

        private static readonly Color Gold =
            new Color32(205, 176, 119, 255);

        private static readonly Color Blue =
            new Color32(108, 172, 235, 255);

        private static readonly Color Red =
            new Color32(222, 103, 88, 255);

        [MenuItem("Arcane Towers/Setup PC Interface")]
        public static void Setup()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            var ui = Object.FindAnyObjectByType<UIManager>();

            if (ui == null)
            {
                Debug.LogError("UIManager not found.");
                return;
            }

            var canvas = ui.GetComponentInParent<Canvas>();

            if (canvas == null)
                canvas = ui.GetComponentInChildren<Canvas>(true);

            if (canvas == null)
            {
                Debug.LogError("Canvas not found.");
                return;
            }

            var bar = Find(canvas.transform, "Card Bar");
            var timer = Find(canvas.transform, "Timer");

            if (bar == null || timer == null)
            {
                Debug.LogError("Card Bar or Timer not found.");
                return;
            }

            Undo.RegisterFullObjectHierarchyUndo(
                canvas.gameObject, "Setup PC Interface");

            var scaler = canvas.GetComponent<CanvasScaler>();

            if (scaler != null)
            {
                scaler.uiScaleMode =
                    CanvasScaler.ScaleMode.ScaleWithScreenSize;

                scaler.referenceResolution =
                    new Vector2(1920, 1080);

                scaler.matchWidthOrHeight = 0.5f;
            }

            var old = canvas.transform.Find("PC Interface");

            if (old != null)
                Undo.DestroyObjectImmediate(old.gameObject);

            var overlay = new GameObject(
                "PC Interface", typeof(RectTransform));

            Undo.RegisterCreatedObjectUndo(
                overlay, "Create Interface");

            overlay.transform.SetParent(
                canvas.transform, false);

            Fit(overlay.GetComponent<RectTransform>(),
                0, 0, 1, 1);

            overlay.transform.SetAsFirstSibling();

            var font = timer.GetComponent<TMP_Text>()?.font;

            // TITLE
            Label(overlay.transform, "Game Title",
                "ARCANE TOWERS", 38, Gold, font,
                0.025f, 0.86f, 0.29f, 0.96f);

            // LEFT PANEL
            var left = Panel(overlay.transform,
                "Controls Panel",
                0.025f, 0.35f, 0.28f, 0.68f);

            Label(left, "Heading", "CONTROLS",
                30, Gold, font,
                0.07f, 0.76f, 0.93f, 0.95f);

            Label(left, "Controls",
                "1 - 4   Select card\n\n" +
                "LMB   Deploy unit\n\n" +
                "RMB   Cancel selection",
                25, Color.white, font,
                0.07f, 0.10f, 0.93f, 0.75f);

            // RIGHT PANEL
            var right = Panel(overlay.transform,
                "Fortress Panel",
                0.72f, 0.35f, 0.975f, 0.68f);

            Label(right, "Enemy Title",
                "ENEMY FORTRESS",
                28, Red, font,
                0.05f, 0.75f, 0.95f, 0.94f);

            var enemyText = Label(right,
                "Enemy HP", "", 32, Color.white, font,
                0.05f, 0.51f, 0.95f, 0.75f);

            Label(right, "Player Title",
                "YOUR FORTRESS",
                28, Blue, font,
                0.05f, 0.27f, 0.95f, 0.48f);

            var playerText = Label(right,
                "Player HP", "", 32, Color.white, font,
                0.05f, 0.03f, 0.95f, 0.27f);

            var status = canvas.GetComponent<HUDSetup>();

            if (status == null)
                status = Undo.AddComponent<HUDSetup>(
                    canvas.gameObject);

            status.playerHP = playerText;
            status.enemyHP = enemyText;

            EditorUtility.SetDirty(status);

            // TIMER
            var timerText = timer.GetComponent<TMP_Text>();

            if (timerText != null)
            {
                timerText.fontSize = 38;
                timerText.color = Gold;
                timerText.fontStyle = FontStyles.Bold;
            }

            // CARD BAR
            Fit(bar.GetComponent<RectTransform>(),
                0.18f, 0.005f, 0.82f, 0.10f);

            var background = bar.GetComponent<Image>();

            if (background != null)
                background.color = Dark;

            for (int i = 1; i <= 4; i++)
            {
                var card = Find(bar, "Card " + i);
                if (card == null) continue;

                float x = 0.15f + (i - 1) * 0.17f;

                Fit(card.GetComponent<RectTransform>(),
                    x, 0.06f, x + 0.16f, 0.94f);

                var image = card.GetComponent<Image>();

                if (image != null)
                    image.color = new Color32(
                        62, 65, 70, 255);

                var icon = Find(card, "Icon");

                if (icon != null)
                {
                    Fit(icon.GetComponent<RectTransform>(),
                        0.03f, 0.04f, 0.97f, 0.96f);

                    var iconImage = icon.GetComponent<Image>();

                    if (iconImage != null)
                    {
                        iconImage.preserveAspect = true;
                        iconImage.raycastTarget = false;
                    }
                }

                var cost = Find(card, "Cost");

                if (cost != null)
                {
                    Fit(cost.GetComponent<RectTransform>(),
                        0.70f, 0.60f, 0.98f, 0.98f);

                    var costText = cost.GetComponent<TMP_Text>();

                    if (costText != null)
                    {
                        costText.fontSize = 30;
                        costText.color = Color.white;
                        costText.fontStyle = FontStyles.Bold;
                    }

                    cost.SetAsLastSibling();
                }

                var key = Find(card, "Key");

                if (key != null)
                {
                    Fit(key.GetComponent<RectTransform>(),
                        0.02f, 0.02f, 0.25f, 0.35f);

                    key.SetAsLastSibling();
                }

                var selected = Find(card, "Selected");

                if (selected != null)
                    selected.SetAsFirstSibling();
            }

            // ENERGY AND NEXT CARD
            var energy = Find(bar, "Energy");

            if (energy != null)
            {
                Fit(energy.GetComponent<RectTransform>(),
                    0.01f, 0.28f, 0.14f, 0.94f);

                var energyText = energy.GetComponent<TMP_Text>();

                if (energyText != null)
                {
                    energyText.fontSize = 35;
                    energyText.color =
                        new Color32(190, 145, 255, 255);
                }
            }

            var track = Find(bar, "Energy Track");

            if (track != null)
                Fit(track.GetComponent<RectTransform>(),
                    0.02f, 0.12f, 0.13f, 0.23f);

            var next = Find(bar, "Next");

            if (next != null)
                Fit(next.GetComponent<RectTransform>(),
                    0.84f, 0.08f, 0.99f, 0.92f);

            // RESULT PANEL
            var result = Find(canvas.transform, "Result");

            if (result != null)
            {
                var resultImage = result.GetComponent<Image>();

                if (resultImage != null)
                    resultImage.color = Dark;

                var title = Find(result, "Title");

                if (title != null)
                {
                    var text = title.GetComponent<TMP_Text>();

                    if (text != null)
                    {
                        text.color = Gold;
                        text.fontSize = 48;
                    }
                }

                result.SetAsLastSibling();
            }

            EditorSceneManager.MarkSceneDirty(
                canvas.gameObject.scene);

            Debug.Log("PC interface installed successfully.");
        }

        private static Transform Find(
            Transform root, string target)
        {
            return root.GetComponentsInChildren<Transform>(true)
                .FirstOrDefault(t => t.name == target);
        }

        private static void Fit(
            RectTransform rect,
            float x1, float y1,
            float x2, float y2)
        {
            if (rect == null) return;

            rect.anchorMin = new Vector2(x1, y1);
            rect.anchorMax = new Vector2(x2, y2);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static Transform Panel(
            Transform parent, string name,
            float x1, float y1, float x2, float y2)
        {
            var obj = new GameObject(
                name, typeof(RectTransform), typeof(Image));

            obj.transform.SetParent(parent, false);

            Fit(obj.GetComponent<RectTransform>(),
                x1, y1, x2, y2);

            var image = obj.GetComponent<Image>();
            image.color = Dark;
            image.raycastTarget = false;

            var outline = obj.AddComponent<Outline>();

            outline.effectColor =
                new Color32(100, 92, 75, 255);

            outline.effectDistance = new Vector2(2, 2);

            return obj.transform;
        }

        private static TMP_Text Label(
            Transform parent, string name,
            string value, float size,
            Color color, TMP_FontAsset font,
            float x1, float y1, float x2, float y2)
        {
            var obj = new GameObject(
                name, typeof(RectTransform),
                typeof(TextMeshProUGUI));

            obj.transform.SetParent(parent, false);

            Fit(obj.GetComponent<RectTransform>(),
                x1, y1, x2, y2);

            var text = obj.GetComponent<TextMeshProUGUI>();

            if (font != null) text.font = font;

            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;

            return text;
        }

#endif
    }
}