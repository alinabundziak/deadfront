using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;
using System.Linq;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace ArcaneTowers
{
    public class MainMenuSetup : MonoBehaviour
    {
        [SerializeField] private Sprite background;
        [SerializeField] private Sprite buttonSprite;
        [SerializeField] private string arenaScene = "Arena";

        private Transform canvas;
        private GameObject mainPage;
        private GameObject helpPage;
        private GameObject settingsPage;
        private TMP_Text volumeText;

        private readonly Color gold =
            new Color32(221, 186, 125, 255);

        private void Awake()
        {
            Time.timeScale = 1f;

            AudioListener.volume =
                PlayerPrefs.GetFloat("MasterVolume", 1f);

            CreateCanvas();
            CreateMainPage();
            CreateHelpPage();
            CreateSettingsPage();

            ShowPage(mainPage);
        }

        private void CreateCanvas()
        {
            var obj = new GameObject(
                "Menu Canvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));

            canvas = obj.transform;

            var c = obj.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = obj.GetComponent<CanvasScaler>();

            scaler.uiScaleMode =
                CanvasScaler.ScaleMode.ScaleWithScreenSize;

            scaler.referenceResolution =
                new Vector2(1920, 1080);

            scaler.matchWidthOrHeight = 0.5f;

            var bg = new GameObject(
                "Background",
                typeof(RectTransform),
                typeof(Image));

            bg.transform.SetParent(canvas, false);

            Fit(bg.transform, 0, 0, 1, 1);

            var image = bg.GetComponent<Image>();

            image.sprite = background;
            image.raycastTarget = false;

            if (EventSystem.current == null)
            {
                var events = new GameObject(
                    "EventSystem", typeof(EventSystem));

#if ENABLE_INPUT_SYSTEM
                var module = events.AddComponent<
                    UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

                module.AssignDefaultActions();
#else
                events.AddComponent<StandaloneInputModule>();
#endif
            }
        }

        // ==============================
        // MAIN MENU
        // ==============================

        private void CreateMainPage()
        {
            mainPage = Page("Main Page");

            Text(mainPage.transform,
                "Title", "ARCANE TOWERS",
                78, gold,
                0.15f, 0.74f, 0.85f, 0.92f);

            Button(mainPage.transform,
                "PLAY", 0.57f, PlayGame);

            Button(mainPage.transform,
                "HOW TO PLAY", 0.45f,
                () => ShowPage(helpPage));

            Button(mainPage.transform,
                "SETTINGS", 0.33f,
                () => ShowPage(settingsPage));

            Button(mainPage.transform,
                "EXIT", 0.21f, ExitGame);
        }

        // ==============================
        // HOW TO PLAY
        // ==============================

        private void CreateHelpPage()
        {
            helpPage = Page("Help Page");

            Text(helpPage.transform,
                "Title", "HOW TO PLAY",
                58, gold,
                0.20f, 0.75f, 0.80f, 0.90f);

            Text(helpPage.transform,
                "Rules",
                "Destroy the enemy fortress " +
                "and protect your own.\n\n" +
                "Deploy units and use spells " +
                "by spending energy.\n\n" +
                "1 - 4 : Select a card\n" +
                "Left mouse button : Deploy\n" +
                "Right mouse button : Cancel selection",
                32, Color.white,
                0.25f, 0.32f, 0.75f, 0.73f);

            Button(helpPage.transform,
                "BACK", 0.15f,
                () => ShowPage(mainPage));
        }

        // ==============================
        // SETTINGS
        // ==============================

        private void CreateSettingsPage()
        {
            settingsPage = Page("Settings Page");

            Text(settingsPage.transform,
                "Title", "SETTINGS",
                58, gold,
                0.20f, 0.79f, 0.80f, 0.94f);

            AudioSettingsUI.Build(
                settingsPage.transform,
                TMP_Settings.defaultFontAsset,
                0.26f, 0.46f, 0.74f, 0.77f);

            Text(settingsPage.transform,
                "Language Label", "LANGUAGE",
                34, gold,
                0.30f, 0.35f, 0.70f, 0.45f);

            Button(settingsPage.transform,
                "English", 0.24f,
                () => LocalizationManager.SetLanguage(0),
                0.30f, 0.49f);

            Button(settingsPage.transform,
                "Українська", 0.24f,
                () => LocalizationManager.SetLanguage(1),
                0.51f, 0.70f);

            Button(settingsPage.transform,
                "BACK", 0.08f,
                () => ShowPage(mainPage));
        }

        private void ChangeVolume(float amount)
        {
            AudioListener.volume = Mathf.Clamp01(
                AudioListener.volume + amount);

            PlayerPrefs.SetFloat(
                "MasterVolume", AudioListener.volume);

            PlayerPrefs.Save();

            UpdateVolumeText();
        }

        private void UpdateVolumeText()
        {
            volumeText.text =
                Mathf.RoundToInt(AudioListener.volume * 100f)
                + "%";
        }

        // ==============================
        // NAVIGATION
        // ==============================

        private void ShowPage(GameObject page)
        {
            mainPage.SetActive(page == mainPage);
            helpPage.SetActive(page == helpPage);
            settingsPage.SetActive(page == settingsPage);
        }

        private void PlayGame()
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(arenaScene);
        }

        private void ExitGame()
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ==============================
        // UI HELPERS
        // ==============================

        private GameObject Page(string name)
        {
            var obj = new GameObject(
                name, typeof(RectTransform));

            obj.transform.SetParent(canvas, false);

            Fit(obj.transform, 0, 0, 1, 1);

            return obj;
        }

        private void Button(
            Transform parent,
            string label,
            float y,
            UnityEngine.Events.UnityAction action,
            float x1 = 0.38f,
            float x2 = 0.62f)
        {
            var obj = new GameObject(
                label,
                typeof(RectTransform),
                typeof(Image),
                typeof(Button));

            obj.transform.SetParent(parent, false);

            Fit(obj.transform,
                x1, y, x2, y + 0.095f);

            var image = obj.GetComponent<Image>();

            image.sprite = buttonSprite;
            image.color = Color.white;

            var btn = obj.GetComponent<Button>();

            btn.targetGraphic = image;
            btn.onClick.AddListener(() =>
            {
                AudioManager.Play("ButtonClick");
                action.Invoke();
            });

            var colors = btn.colors;

            colors.normalColor = Color.white;

            colors.highlightedColor =
                new Color32(255, 222, 161, 255);

            colors.pressedColor =
                new Color32(170, 141, 100, 255);

            btn.colors = colors;

            Text(obj.transform,
                "Label", label, 32, gold,
                0.05f, 0.05f, 0.95f, 0.95f);
        }

        private TMP_Text Text(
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

            Fit(obj.transform, x1, y1, x2, y2);

            var text = obj.GetComponent<TextMeshProUGUI>();

            text.text = value;
            text.fontSize = size;
            text.color = color;

            text.fontStyle = FontStyles.Bold;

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
            var rect = target.GetComponent<RectTransform>();

            rect.anchorMin = new Vector2(x1, y1);
            rect.anchorMax = new Vector2(x2, y2);

            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        // ==============================
        // AUTOMATIC SCENE CREATION
        // ==============================

#if UNITY_EDITOR

        [MenuItem("Arcane Towers/Create Main Menu")]
        public static void CreateMenu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            string menuPath = "Assets/Scenes/MainMenu.unity";
            string arenaPath = "Assets/Scenes/Arena.unity";

            var active = SceneManager.GetActiveScene();

            if (active.name == "Arena")
                arenaPath = active.path;

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(
                arenaPath) == null)
            {
                Debug.LogError("Arena scene not found.");
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(
                menuPath) != null)
            {
                Debug.LogWarning("MainMenu already exists.");
                return;
            }

            var bg = AssetDatabase.LoadAssetAtPath<Sprite>(
                "Assets/Sprites/UI/Background.png");

            var btn = AssetDatabase.LoadAssetAtPath<Sprite>(
                "Assets/Sprites/UI/Button.png");

            if (bg == null || btn == null)
            {
                Debug.LogError("Menu sprites not found.");
                return;
            }

            if (!EditorSceneManager
                .SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            var scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);

            var camera = new GameObject(
                "Main Camera",
                typeof(Camera),
                typeof(AudioListener));

            camera.tag = "MainCamera";

            camera.GetComponent<Camera>().orthographic = true;

            camera.transform.position =
                new Vector3(0, 0, -10);

            var root = new GameObject("Main Menu");

            var menu = root.AddComponent<MainMenuSetup>();

            menu.background = bg;
            menu.buttonSprite = btn;

            menu.arenaScene = arenaPath.Replace(".unity", "");

            EditorSceneManager.SaveScene(scene, menuPath);

            var otherScenes = EditorBuildSettings.scenes
                .Where(s => s.path != menuPath &&
                            s.path != arenaPath);

            EditorBuildSettings.scenes =
                new[]
                {
                    new EditorBuildSettingsScene(menuPath, true),
                    new EditorBuildSettingsScene(arenaPath, true)
                }
                .Concat(otherScenes)
                .ToArray();

            AssetDatabase.SaveAssets();

            Debug.Log("Main Menu created successfully!");
        }

#endif
    }
}