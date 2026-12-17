using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace ArcaneTowers
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private Sprite buttonSprite;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private Button restartButton;
        [SerializeField] private TMP_FontAsset font;

        private GameObject pausePanel;
        private GameObject settingsPanel;
        private GameObject pauseButton;

        private PlayerInputController playerInput;
        private AIController aiController;

        private bool paused;
        private bool playerInputWasEnabled;
        private bool aiWasEnabled;

        private float previousTimeScale = 1f;

        private readonly Color gold =
            new Color32(221, 186, 125, 255);

        private void Awake()
        {
            playerInput =
                FindAnyObjectByType<PlayerInputController>();

            aiController =
                FindAnyObjectByType<AIController>();

            CreateResultButton();
            CreatePauseButton();
            CreatePausePanel();
            CreateSettingsPanel();
        }

        private void Update()
        {
            bool playing =
                GameManager.Instance != null &&
                GameManager.Instance.State ==
                MatchState.Playing;

            bool finished =
                resultPanel != null &&
                resultPanel.activeInHierarchy;

            if (pauseButton != null)
            {
                pauseButton.SetActive(
                    playing && !finished && !paused);
            }

            if (!playing || finished)
                return;

            bool escapePressed = false;

#if ENABLE_INPUT_SYSTEM
            var keyboard =
                UnityEngine.InputSystem.Keyboard.current;

            escapePressed = keyboard != null &&
                            keyboard.escapeKey.wasPressedThisFrame;
#else
            escapePressed = Input.GetKeyDown(KeyCode.Escape);
#endif

            if (escapePressed)
                TogglePause();
        }

        private void TogglePause()
        {
            if (settingsPanel != null &&
                settingsPanel.activeSelf)
            {
                CloseSettings();
                return;
            }

            if (paused)
                Resume();
            else
                Pause();
        }

        private void Pause()
        {
            if (paused ||
                GameManager.Instance == null ||
                GameManager.Instance.State != MatchState.Playing)
                return;

            paused = true;

            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;

            AudioManager.SetMusicPaused(true);

            if (playerInput != null)
            {
                playerInputWasEnabled = playerInput.enabled;
                playerInput.enabled = false;
            }

            if (aiController != null)
            {
                aiWasEnabled = aiController.enabled;
                aiController.enabled = false;
            }

            pausePanel.SetActive(true);
            pausePanel.transform.SetAsLastSibling();
        }

        private void Resume()
        {
            if (!paused)
                return;

            paused = false;

            Time.timeScale = previousTimeScale;

            AudioManager.SetMusicPaused(false);

            if (playerInput != null)
                playerInput.enabled = playerInputWasEnabled;

            if (aiController != null)
                aiController.enabled = aiWasEnabled;

            pausePanel.SetActive(false);
            settingsPanel.SetActive(false);
        }

        private void OpenSettings()
        {
            if (!paused)
                return;

            pausePanel.SetActive(false);
            settingsPanel.SetActive(true);
            settingsPanel.transform.SetAsLastSibling();
        }

        private void CloseSettings()
        {
            settingsPanel.SetActive(false);
            pausePanel.SetActive(true);
            pausePanel.transform.SetAsLastSibling();
        }

        private void Restart()
        {
            Time.timeScale = 1f;

            AudioManager.SetMusicPaused(false);

            paused = false;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name);
        }

        private void MainMenu()
        {
            Time.timeScale = 1f;

            AudioManager.SetMusicPaused(false);

            paused = false;

            SceneManager.LoadScene("MainMenu");
        }

        private void OnDestroy()
        {
            if (paused)
            {
                Time.timeScale = 1f;
                AudioManager.SetMusicPaused(false);
            }
        }

        private void CreatePauseButton()
        {
            pauseButton = CreateButton(
                transform,
                "Pause Button",
                "II",
                0.93f, 0.935f,
                0.985f, 0.99f,
                Pause
            ).gameObject;

            pauseButton.SetActive(false);
        }

        private GameObject CreatePanel(
            string name,
            float x1, float y1,
            float x2, float y2)
        {
            var panel = new GameObject(
                name,
                typeof(RectTransform),
                typeof(Image));

            panel.transform.SetParent(transform, false);

            Fit(panel.transform, 0, 0, 1, 1);

            panel.GetComponent<Image>().color =
                new Color(0f, 0f, 0f, 0.82f);

            var background = new GameObject(
                "Menu Background",
                typeof(RectTransform),
                typeof(Image));

            background.transform.SetParent(
                panel.transform, false);

            Fit(background.transform,
                x1, y1, x2, y2);

            background.GetComponent<Image>().color =
                new Color32(25, 30, 35, 255);

            return panel;
        }

        private void CreatePausePanel()
        {
            pausePanel = CreatePanel(
                "Pause Panel",
                0.32f, 0.15f,
                0.68f, 0.83f);

            CreateText(
                pausePanel.transform,
                "Title",
                "PAUSED",
                60,
                0.32f, 0.68f,
                0.68f, 0.80f);

            CreateButton(
                pausePanel.transform,
                "Resume",
                "RESUME",
                0.39f, 0.55f,
                0.61f, 0.65f,
                Resume);

            CreateButton(
                pausePanel.transform,
                "Settings",
                "SETTINGS",
                0.39f, 0.43f,
                0.61f, 0.53f,
                OpenSettings);

            CreateButton(
                pausePanel.transform,
                "Restart",
                "RESTART",
                0.39f, 0.31f,
                0.61f, 0.41f,
                Restart);

            CreateButton(
                pausePanel.transform,
                "Main Menu",
                "MAIN MENU",
                0.39f, 0.19f,
                0.61f, 0.29f,
                MainMenu);

            pausePanel.SetActive(false);
        }

        private void CreateSettingsPanel()
        {
            settingsPanel = CreatePanel(
                "Pause Settings",
                0.24f, 0.12f,
                0.76f, 0.88f);

            CreateText(
                settingsPanel.transform,
                "Title",
                "SETTINGS",
                58,
                0.30f, 0.75f,
                0.70f, 0.85f);

            AudioSettingsUI.Build(
                settingsPanel.transform,
                font != null
                    ? font
                    : TMP_Settings.defaultFontAsset,
                0.29f, 0.43f,
                0.71f, 0.73f);

            CreateText(
                settingsPanel.transform,
                "Language Label",
                "LANGUAGE",
                32,
                0.30f, 0.34f,
                0.70f, 0.42f);

            CreateButton(
                settingsPanel.transform,
                "English",
                "English",
                0.30f, 0.25f,
                0.49f, 0.33f,
                () => LocalizationManager.SetLanguage(0));

            CreateButton(
                settingsPanel.transform,
                "Ukrainian",
                "Українська",
                0.51f, 0.25f,
                0.70f, 0.33f,
                () => LocalizationManager.SetLanguage(1));

            CreateButton(
                settingsPanel.transform,
                "Back",
                "BACK",
                0.39f, 0.15f,
                0.61f, 0.23f,
                CloseSettings);

            settingsPanel.SetActive(false);
        }

        private void CreateResultButton()
        {
            if (restartButton == null)
                return;

            var parent = restartButton.transform.parent;

            Fit(restartButton.transform,
                0.06f, 0.08f,
                0.48f, 0.27f);

            var restartText =
                restartButton.GetComponentInChildren<TMP_Text>();

            if (restartText != null)
            {
                restartText.text = "RESTART";
                restartText.color = gold;
                restartText.fontSize = 26f;
            }

            CreateButton(
                parent,
                "Return To Menu",
                "MAIN MENU",
                0.52f, 0.08f,
                0.94f, 0.27f,
                MainMenu);
        }

        private Button CreateButton(
            Transform parent,
            string name,
            string label,
            float x1, float y1,
            float x2, float y2,
            UnityEngine.Events.UnityAction action)
        {
            var obj = new GameObject(
                name,
                typeof(RectTransform),
                typeof(Image),
                typeof(Button));

            obj.transform.SetParent(parent, false);

            Fit(obj.transform, x1, y1, x2, y2);

            var image = obj.GetComponent<Image>();

            image.sprite = buttonSprite;
            image.color = Color.white;

            var button = obj.GetComponent<Button>();

            button.targetGraphic = image;

            button.onClick.AddListener(() =>
            {
                AudioManager.Play("ButtonClick");
                action.Invoke();
            });

            obj.AddComponent<ButtonHoverSound>();

            var colors = button.colors;

            colors.normalColor = Color.white;

            colors.highlightedColor =
                new Color32(255, 222, 161, 255);

            colors.pressedColor =
                new Color32(170, 140, 100, 255);

            button.colors = colors;

            CreateText(
                obj.transform,
                "Label",
                label,
                28,
                0.03f, 0.05f,
                0.97f, 0.95f);

            return button;
        }

        private TMP_Text CreateText(
            Transform parent,
            string name,
            string value,
            float size,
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

            if (font != null)
                text.font = font;

            text.text = value;
            text.fontSize = size;
            text.color = gold;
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

#if UNITY_EDITOR

        [MenuItem("Arcane Towers/Install Pause Menu")]
        public static void Install()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            var ui = Object.FindAnyObjectByType<UIManager>();

            if (ui == null)
            {
                Debug.LogError("Open Arena scene first.");
                return;
            }

            var data = new SerializedObject(ui);

            var restartProperty =
                data.FindProperty("restartButton");

            if (restartProperty == null)
            {
                Debug.LogError("Restart button not found.");
                return;
            }

            var restart =
                restartProperty.objectReferenceValue as Button;

            if (restart == null)
            {
                Debug.LogError("Restart button not assigned.");
                return;
            }

            var canvas =
                restart.GetComponentInParent<Canvas>(true);

            if (canvas == null)
                return;

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(
                "Assets/Sprites/UI/Button.png");

            if (sprite == null)
            {
                Debug.LogError("Button.png not found.");
                return;
            }

            var menu = canvas.GetComponent<PauseMenu>();

            if (menu == null)
                menu = Undo.AddComponent<PauseMenu>(
                    canvas.gameObject);

            Undo.RecordObject(menu, "Install Pause Menu");

            menu.buttonSprite = sprite;
            menu.restartButton = restart;

            var resultProperty =
                data.FindProperty("resultPanel");

            if (resultProperty != null)
            {
                menu.resultPanel =
                    resultProperty.objectReferenceValue
                    as GameObject;
            }

            if (menu.resultPanel == null)
                menu.resultPanel =
                    restart.transform.parent.gameObject;

            var text =
                restart.GetComponentInChildren<TMP_Text>(true);

            if (text != null)
                menu.font = text.font;

            EditorUtility.SetDirty(menu);

            EditorSceneManager.MarkSceneDirty(
                canvas.gameObject.scene);

            Debug.Log("Pause menu installed successfully!");
        }

#endif
    }
}