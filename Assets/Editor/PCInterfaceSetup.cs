using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

namespace ArcaneTowers
{
    public static class PCInterfaceSetup
    {
        private const string Folder = "Assets/Sprites/UI/";

        private static readonly Color Gold =
            new Color32(221, 186, 125, 255);

        private static readonly Color Dark =
            new Color32(28, 29, 30, 255);

        private static readonly Color Purple =
            new Color32(177, 125, 235, 255);

        [MenuItem("Arcane Towers/Install PC Interface")]
        public static void Setup()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Stop Play mode first.");
                return;
            }

            Sprite background = Load("Background");
            Sprite frame = Load("CardFrame");
            Sprite panel = Load("Panel");
            Sprite button = Load("Button");

            if (background == null || frame == null ||
                panel == null || button == null)
            {
                Debug.LogError(
                    "Check PNG files in Assets/Sprites/UI/");
                return;
            }

            var manager =
                Object.FindAnyObjectByType<UIManager>();

            var camera = Camera.main;

            if (manager == null || camera == null)
            {
                Debug.LogError("UIManager or Camera not found.");
                return;
            }

            var data = new SerializedObject(manager);

            var slots = data.FindProperty("slots");

            if (slots == null || slots.arraySize < 4)
            {
                Debug.LogError("Card slots not found.");
                return;
            }

            var firstButton = slots.GetArrayElementAtIndex(0)
                .FindPropertyRelative("button")
                .objectReferenceValue as Button;

            if (firstButton == null)
            {
                Debug.LogError("Card button not found.");
                return;
            }

            var canvas =
                firstButton.GetComponentInParent<Canvas>();

            if (canvas == null)
            {
                Debug.LogError("Canvas not found.");
                return;
            }

            var bar = Find(canvas.transform, "Card Bar");

            if (bar == null)
                bar = firstButton.transform.parent;

            Undo.RegisterFullObjectHierarchyUndo(
                canvas.gameObject, "PC Interface");

            Undo.RecordObject(camera, "Camera layout");

            // ==============================
            // 1. BACKGROUND
            // ==============================

            camera.orthographicSize =
                Mathf.Max(camera.orthographicSize, 13.3f);

            var oldBackground =
                camera.transform.Find("PC_Background");

            if (oldBackground != null)
                Undo.DestroyObjectImmediate(
                    oldBackground.gameObject);

            var bg = new GameObject("PC_Background");

            Undo.RegisterCreatedObjectUndo(
                bg, "Create Background");

            bg.transform.SetParent(camera.transform, false);

            bg.transform.localPosition =
                new Vector3(0, 0, 20);

            var renderer = bg.AddComponent<SpriteRenderer>();

            renderer.sprite = background;

            renderer.sortingLayerID =
                SortingLayer.layers[0].id;

            renderer.sortingOrder = -32768;

            float height = camera.orthographicSize * 2f;
            float width = height * 16f / 9f;

            float scale = Mathf.Max(
                width / background.bounds.size.x,
                height / background.bounds.size.y);

            bg.transform.localScale =
                new Vector3(scale, scale, 1f);

            // ==============================
            // 2. CANVAS
            // ==============================

            var scaler = canvas.GetComponent<CanvasScaler>();

            if (scaler != null)
            {
                scaler.uiScaleMode =
                    CanvasScaler.ScaleMode.ScaleWithScreenSize;

                scaler.referenceResolution =
                    new Vector2(1920, 1080);

                scaler.matchWidthOrHeight = 0.5f;
            }

            // ==============================
            // 3. CARD PANEL
            // ==============================

            Fit(bar, 0.24f, 0.008f, 0.76f, 0.146f);

            var barImage = bar.GetComponent<Image>();

            if (barImage != null)
                Skin(barImage, panel);

            // ==============================
            // 4. CARDS
            // ==============================

            for (int i = 0; i < 4; i++)
            {
                var slot = slots.GetArrayElementAtIndex(i);

                var cardButton = slot
                    .FindPropertyRelative("button")
                    .objectReferenceValue as Button;

                var icon = slot
                    .FindPropertyRelative("icon")
                    .objectReferenceValue as Image;

                var cost = slot
                    .FindPropertyRelative("costText")
                    .objectReferenceValue as TMP_Text;

                if (cardButton == null || icon == null)
                    continue;

                Transform card = cardButton.transform;

                float x = 0.19f + i * 0.135f;

                Fit(card, x, 0.15f, x + 0.125f, 0.85f);

                var cardImage = card.GetComponent<Image>();

                if (cardImage != null)
                {
                    cardImage.sprite = null;
                    cardImage.color = Dark;
                }

                var colors = cardButton.colors;

                colors.normalColor = Dark;
                colors.highlightedColor =
                    new Color32(85, 77, 64, 255);

                colors.pressedColor =
                    new Color32(130, 105, 65, 255);

                colors.selectedColor = Dark;
                colors.disabledColor =
                    new Color32(45, 45, 45, 255);

                cardButton.colors = colors;

                // Portrait

                Fit(icon.transform,
                    0.055f, 0.055f, 0.945f, 0.945f);

                icon.preserveAspect = true;

                // Metallic frame

                var border = AddImage(
                    card, "PC_CardFrame", frame);

                Fit(border.transform, 0, 0, 1, 1);

                // Energy cost

                if (cost != null)
                {
                    var badge = AddImage(
                        card, "PC_CostBadge", null);

                    badge.color =
                        new Color32(76, 43, 113, 255);

                    Fit(badge.transform,
                        0.66f, 0.73f, 0.96f, 0.96f);

                    Fit(cost.transform,
                        0.66f, 0.73f, 0.96f, 0.96f);

                    StyleText(cost, 28, Color.white);

                    cost.transform.SetAsLastSibling();
                }

                // Keyboard shortcut

                var key = Find(card, "Key");

                if (key != null)
                {
                    Fit(key, 0.05f, 0.02f, 0.3f, 0.20f);

                    var keyText = key.GetComponent<TMP_Text>();

                    if (keyText != null)
                    {
                        keyText.text = (i + 1).ToString();

                        StyleText(keyText, 22, Gold);
                    }

                    key.SetAsLastSibling();
                }

                // Selected card highlight

                var selectedProperty =
                    slot.FindPropertyRelative("selectedFrame");

                var selected = selectedProperty != null
                    ? selectedProperty.objectReferenceValue
                        as GameObject
                    : null;

                if (selected != null)
                {
                    var selectedImage =
                        selected.GetComponent<Image>();

                    if (selectedImage != null)
                    {
                        Skin(selectedImage, frame);

                        selectedImage.color = Gold;
                        selectedImage.raycastTarget = false;
                    }

                    Fit(selected.transform,
                        -0.035f, -0.025f, 1.035f, 1.025f);

                    selected.transform.SetAsLastSibling();
                }

                if (cost != null)
                    cost.transform.SetAsLastSibling();

                if (key != null)
                    key.SetAsLastSibling();
            }

            // ==============================
            // 5. ENERGY
            // ==============================

            var energy = Get<TMP_Text>(data, "energyText");

            if (energy != null)
            {
                Fit(energy.transform,
                    0.02f, 0.28f, 0.16f, 0.83f);

                StyleText(energy, 42, Purple);

                var label = AddText(
                    bar, "PC_EnergyLabel",
                    "ENERGY", energy.font, 18, Gold);

                Fit(label.transform,
                    0.02f, 0.79f, 0.16f, 0.96f);
            }

            var track = Find(bar, "Energy Track");

            if (track != null)
            {
                Fit(track,
                    0.025f, 0.14f, 0.155f, 0.23f);

                var image = track.GetComponent<Image>();

                if (image != null)
                    image.color = Dark;
            }

            var fill = Get<Image>(data, "energyFill");

            if (fill != null)
            {
                fill.color = Purple;

                if (track != null &&
                    fill.transform.parent == track)
                {
                    Fit(fill.transform, 0, 0, 1, 1);
                }
                else if (fill.transform.parent == bar)
                {
                    Fit(fill.transform,
                        0.025f, 0.14f, 0.155f, 0.23f);
                }
            }

            // ==============================
            // 6. NEXT CARD
            // ==============================

            var next = Get<Image>(data, "nextCardIcon");

            if (next != null)
            {
                Fit(next.transform,
                    0.80f, 0.22f, 0.91f, 0.93f);

                next.preserveAspect = true;

                var nextBorder = AddImage(
                    next.transform, "PC_NextFrame", frame);

                Fit(nextBorder.transform, 0, 0, 1, 1);

                if (energy != null)
                {
                    var label = AddText(
                        bar, "PC_NextLabel",
                        "NEXT", energy.font, 18, Gold);

                    Fit(label.transform,
                        0.78f, 0.02f, 0.93f, 0.22f);
                }
            }

            // ==============================
            // 7. MATCH TIMER
            // ==============================

            var timer = Get<TMP_Text>(data, "timerText");

            if (timer != null)
            {
                var timerPanel = AddImage(
                    timer.transform.parent,
                    "PC_TimerPanel", panel);

                Fit(timerPanel.transform,
                    0.445f, 0.94f, 0.555f, 0.995f);

                timerPanel.transform.SetAsFirstSibling();

                Fit(timer.transform,
                    0.445f, 0.94f, 0.555f, 0.995f);

                StyleText(timer, 36, Gold);
            }

            // ==============================
            // 8. RESULT SCREEN
            // ==============================

            var title = Get<TMP_Text>(data, "resultTitle");

            if (title != null)
                StyleText(title, 48, Gold);

            var reason = Get<TMP_Text>(data, "resultReason");

            if (reason != null)
                StyleText(reason, 26, Color.white);

            var restart = Get<Button>(data, "restartButton");

            if (restart != null)
            {
                var image = restart.targetGraphic as Image;

                if (image != null)
                    Skin(image, button);

                var colors = restart.colors;
                colors.normalColor = Color.white;
                restart.colors = colors;
            }

            EditorSceneManager.MarkSceneDirty(
                canvas.gameObject.scene);

            Debug.Log("PC interface installed successfully!");
        }

        private static Sprite Load(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(
                Folder + name + ".png");
        }

        private static T Get<T>(
            SerializedObject obj, string name)
            where T : Object
        {
            var property = obj.FindProperty(name);

            return property != null
                ? property.objectReferenceValue as T
                : null;
        }

        private static Transform Find(
            Transform root, string name)
        {
            foreach (Transform child in
                root.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == name)
                    return child;
            }

            return null;
        }

        private static void Fit(
            Transform target,
            float x1, float y1,
            float x2, float y2)
        {
            var rect = target as RectTransform;

            if (rect == null) return;

            rect.anchorMin = new Vector2(x1, y1);
            rect.anchorMax = new Vector2(x2, y2);

            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void Skin(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            image.color = Color.white;
            image.type = Image.Type.Simple;
            image.preserveAspect = false;
        }

        private static Image AddImage(
            Transform parent, string name, Sprite sprite)
        {
            var existing = parent.Find(name);

            if (existing != null)
                Undo.DestroyObjectImmediate(existing.gameObject);

            var obj = new GameObject(
                name, typeof(RectTransform), typeof(Image));

            Undo.RegisterCreatedObjectUndo(obj, "Create Image");

            obj.transform.SetParent(parent, false);

            var image = obj.GetComponent<Image>();

            Skin(image, sprite);

            image.raycastTarget = false;

            return image;
        }

        private static TMP_Text AddText(
            Transform parent,
            string name,
            string value,
            TMP_FontAsset font,
            float size,
            Color color)
        {
            var old = parent.Find(name);

            if (old != null)
                Undo.DestroyObjectImmediate(old.gameObject);

            var obj = new GameObject(
                name,
                typeof(RectTransform),
                typeof(TextMeshProUGUI));

            Undo.RegisterCreatedObjectUndo(obj, "Create Text");

            obj.transform.SetParent(parent, false);

            var text = obj.GetComponent<TextMeshProUGUI>();

            text.font = font;
            text.text = value;

            StyleText(text, size, color);

            return text;
        }

        private static void StyleText(
            TMP_Text text, float size, Color color)
        {
            text.fontSize = size;
            text.color = color;
            text.fontStyle = FontStyles.Bold;

            text.alignment =
                TextAlignmentOptions.Center;

            text.raycastTarget = false;
        }
    }
}