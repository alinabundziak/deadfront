using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ArcaneTowers
{
    public static class AudioSettingsUI
    {
        public static void Build(
            Transform parent,
            TMP_FontAsset font,
            float x1, float y1,
            float x2, float y2)
        {
            var root = new GameObject(
                "Audio Settings",
                typeof(RectTransform));

            root.transform.SetParent(parent, false);

            Fit(root.transform, x1, y1, x2, y2);

            CreateRow(
                root.transform, font,
                "MASTER VOLUME",
                AudioManager.MasterVolume,
                AudioManager.SetMasterVolume,
                0.67f, 1f);

            CreateRow(
                root.transform, font,
                "MUSIC VOLUME",
                AudioManager.MusicVolume,
                AudioManager.SetMusicVolume,
                0.33f, 0.66f);

            CreateRow(
                root.transform, font,
                "EFFECTS VOLUME",
                AudioManager.EffectsVolume,
                AudioManager.SetEffectsVolume,
                0f, 0.32f);
        }

        private static void CreateRow(
            Transform parent,
            TMP_FontAsset font,
            string label,
            float value,
            Action<float> callback,
            float y1, float y2)
        {
            var row = new GameObject(
                label, typeof(RectTransform));

            row.transform.SetParent(parent, false);

            Fit(row.transform, 0f, y1, 1f, y2);

            CreateText(
                row.transform, font, label,
                25f, 0f, 0f, 0.38f, 1f);

            var percent = CreateText(
                row.transform, font,
                Mathf.RoundToInt(value * 100f) + "%",
                25f, 0.87f, 0f, 1f, 1f);

            var sliderObject =
                DefaultControls.CreateSlider(
                    new DefaultControls.Resources());

            sliderObject.transform.SetParent(
                row.transform, false);

            Fit(sliderObject.transform,
                0.40f, 0.25f, 0.85f, 0.75f);

            var slider =
                sliderObject.GetComponent<Slider>();

            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = value;

            var fill =
                slider.fillRect.GetComponent<Image>();

            if (fill != null)
            {
                fill.color =
                    new Color32(156, 117, 65, 255);
            }

            var handle =
                slider.handleRect.GetComponent<Image>();

            if (handle != null)
            {
                handle.color =
                    new Color32(221, 186, 125, 255);
            }

            slider.onValueChanged.AddListener(v =>
            {
                callback(v);

                percent.text =
                    Mathf.RoundToInt(v * 100f) + "%";
            });
        }

        private static TMP_Text CreateText(
            Transform parent,
            TMP_FontAsset font,
            string value,
            float size,
            float x1, float y1,
            float x2, float y2)
        {
            var obj = new GameObject(
                "Label",
                typeof(RectTransform),
                typeof(TextMeshProUGUI));

            obj.transform.SetParent(parent, false);

            Fit(obj.transform, x1, y1, x2, y2);

            var text = obj.GetComponent<TextMeshProUGUI>();

            if (font != null)
                text.font = font;

            text.text = value;
            text.fontSize = size;
            text.color = new Color32(221, 186, 125, 255);
            text.alignment = TextAlignmentOptions.Center;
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
    }
}