using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace ArcaneTowers
{
    public class LocalizationManager : MonoBehaviour
    {
        public static int Language { get; private set; }

        private float nextRefresh;

        private static readonly Dictionary<string, string[]> translations =
            new Dictionary<string, string[]>(
                StringComparer.OrdinalIgnoreCase);

        [RuntimeInitializeOnLoadMethod(
            RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            Language = Mathf.Clamp(
                PlayerPrefs.GetInt("GameLanguage", 0),
                0, 1);

            translations.Clear();

            Add("MUSIC VOLUME", "ГУЧНІСТЬ МУЗИКИ");
            Add("EFFECTS VOLUME", "ГУЧНІСТЬ ЕФЕКТІВ");

            Add("PLAY", "ГРАТИ");
            Add("HOW TO PLAY", "ЯК ГРАТИ");
            Add("SETTINGS", "НАЛАШТУВАННЯ");
            Add("EXIT", "ВИЙТИ");
            Add("BACK", "НАЗАД");

            Add("LANGUAGE", "МОВА");
            Add("MASTER VOLUME", "ГОЛОВНА ГУЧНІСТЬ");
            Add("VOLUME +", "ГУЧНІСТЬ +");
            Add("VOLUME -", "ГУЧНІСТЬ -");

            Add("PAUSED", "ПАУЗА");
            Add("RESUME", "ПРОДОВЖИТИ");
            Add("RESTART", "ЗАНОВО");
            Add("MAIN MENU", "ГОЛОВНЕ МЕНЮ");

            Add("VICTORY", "ПЕРЕМОГА");
            Add("DEFEAT", "ПОРАЗКА");
            Add("DRAW", "НІЧИЯ");

            Add("ENERGY", "ЕНЕРГІЯ");
            Add("NEXT", "ДАЛІ");

            Add("ARCHER", "ЛУЧНИК");
            Add("WARRIOR", "ВОЇН");
            Add("DRONE", "ДРОН");
            Add("GOLEM", "ГОЛЕМ");
            Add("FIREBALL", "ВОГНЯНА КУЛЯ");
            Add("HEAL", "ЛІКУВАННЯ");

            Add("YOUR FORTRESS", "ТВОЯ ФОРТЕЦЯ");
            Add("ENEMY FORTRESS", "ВОРОЖА ФОРТЕЦЯ");

            Add(
                "The main fortress has been destroyed",
                "Головну фортецю знищено");

            Add(
                "The enemy fortress has been destroyed",
                "Ворожу фортецю знищено");

            Add(
                "Time is up",
                "Час вичерпано");

            Add(
                "Destroy the enemy fortress and protect your own.\n\n" +
                "Deploy units and use spells by spending energy.\n\n" +
                "1 - 4 : Select a card\n" +
                "Left mouse button : Deploy\n" +
                "Right mouse button : Cancel selection",

                "Знищ ворожу фортецю та захисти свою.\n\n" +
                "Розміщуй юнітів і використовуй заклинання, витрачаючи енергію.\n\n" +
                "1 - 4 : Вибір картки\n" +
                "Ліва кнопка миші : Розміщення\n" +
                "Права кнопка миші : Скасування вибору"
            );

            var obj = new GameObject("Localization Manager");

            DontDestroyOnLoad(obj);

            obj.AddComponent<LocalizationManager>();
        }

        private static void Add(
            string english, string ukrainian)
        {
            string[] pair = { english, ukrainian };

            translations[english] = pair;
            translations[ukrainian] = pair;
        }

        public static void SetLanguage(int language)
        {
            Language = Mathf.Clamp(language, 0, 1);

            PlayerPrefs.SetInt("GameLanguage", Language);
            PlayerPrefs.Save();

            RefreshAll();
        }

        public static string Translate(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            if (translations.TryGetValue(value, out var pair))
                return pair[Language];

            return value;
        }

        private void LateUpdate()
        {
            if (Time.unscaledTime < nextRefresh)
                return;

            nextRefresh = Time.unscaledTime + 0.25f;

            RefreshAll();
        }

        public static void RefreshAll()
        {
            var texts = FindObjectsByType<TMP_Text>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            foreach (var text in texts)
            {
                if (text == null)
                    continue;

                string translated = Translate(text.text);

                if (text.text != translated)
                    text.text = translated;
            }
        }
    }
}