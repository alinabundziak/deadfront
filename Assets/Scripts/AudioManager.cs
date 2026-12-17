using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ArcaneTowers
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField] private AudioClip[] clips;

        private AudioSource musicSource;
        private AudioSource sfxSource;

        public static float MasterVolume =>
            Mathf.Clamp01(PlayerPrefs.GetFloat("MasterVolume", 1f));

        public static float MusicVolume =>
            Mathf.Clamp01(PlayerPrefs.GetFloat("MusicVolume", 1f));

        public static float EffectsVolume =>
            Mathf.Clamp01(PlayerPrefs.GetFloat("EffectsVolume", 1f));

        private readonly Dictionary<string, AudioClip> sounds =
            new Dictionary<string, AudioClip>(
                StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, float> lastPlayed =
            new Dictionary<string, float>(
                StringComparer.OrdinalIgnoreCase);

        [RuntimeInitializeOnLoadMethod(
            RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (Instance != null)
                return;

            var prefab = Resources.Load<GameObject>("ArcaneAudio");

            if (prefab != null)
                Instantiate(prefab);
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            DontDestroyOnLoad(gameObject);

            foreach (var clip in clips)
            {
                if (clip != null)
                    sounds[clip.name] = clip;
            }

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = 0.28f * MusicVolume;
            musicSource.spatialBlend = 0f;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
            sfxSource.volume = 0.65f * EffectsVolume;
            sfxSource.spatialBlend = 0f;

            AudioListener.volume = MasterVolume;

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnSceneLoaded(
            Scene scene, LoadSceneMode mode)
        {
            lastPlayed.Clear();

            if (scene.name == "MainMenu")
            {
                PlayMusic("MenuMusic");
            }
            else if (scene.name == "Arena")
            {
                PlayMusic("BattleMusic");
            }

            var buttons = FindObjectsByType<Button>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            foreach (var button in buttons)
            {
                if (button.GetComponent<ButtonHoverSound>() == null)
                {
                    button.gameObject.AddComponent<ButtonHoverSound>();
                }
            }
        }

        public static void SetMasterVolume(float value)
        {
            value = Mathf.Clamp01(value);

            AudioListener.volume = value;

            PlayerPrefs.SetFloat("MasterVolume", value);
            PlayerPrefs.Save();
        }

        public static void SetMusicVolume(float value)
        {
            value = Mathf.Clamp01(value);

            PlayerPrefs.SetFloat("MusicVolume", value);
            PlayerPrefs.Save();

            if (Instance != null && Instance.musicSource != null)
            {
                Instance.musicSource.volume = 0.28f * value;
            }
        }

        public static void SetEffectsVolume(float value)
        {
            value = Mathf.Clamp01(value);

            PlayerPrefs.SetFloat("EffectsVolume", value);
            PlayerPrefs.Save();

            if (Instance != null && Instance.sfxSource != null)
            {
                Instance.sfxSource.volume = 0.65f * value;
            }
        }

        private void PlayMusic(string name)
        {
            if (!sounds.TryGetValue(name, out var clip))
                return;

            if (musicSource.clip == clip &&
                musicSource.isPlaying)
                return;

            musicSource.Stop();
            musicSource.clip = clip;
            musicSource.Play();
        }

        public static void Play(
            string name, float volume = 1f)
        {
            if (Instance == null)
                return;

            Instance.PlayEffect(name, volume);
        }

        private void PlayEffect(
            string name, float volume)
        {
            if (!sounds.TryGetValue(name, out var clip))
                return;

            float now = Time.unscaledTime;

            if (lastPlayed.TryGetValue(name, out float last) &&
                now - last < 0.1f)
                return;

            lastPlayed[name] = now;

            sfxSource.PlayOneShot(
                clip, Mathf.Clamp01(volume));
        }

        public static void PlayUnitAttack(UnitData data)
        {
            if (data == null)
                return;

            string name = data.name.ToLowerInvariant();

            if (name.Contains("shooter") ||
                name.Contains("archer"))
            {
                Play("ArcherAttack", 0.65f);
            }
            else if (name.Contains("soldier") ||
                     name.Contains("warrior"))
            {
                Play("WarriorAttack", 0.7f);
            }
            else if (name.Contains("drone"))
            {
                Play("DroneAttack", 0.5f);
            }
            else if (name.Contains("mutant") ||
                     name.Contains("golem"))
            {
                Play("GolemAttack", 0.85f);
            }
        }

        public static void SetMusicPaused(bool paused)
        {
            if (Instance == null ||
                Instance.musicSource == null)
                return;

            if (paused)
                Instance.musicSource.Pause();
            else
                Instance.musicSource.UnPause();
        }

        public static void PlayUnitDeath(UnitData data)
        {
            if (data == null)
                return;

            string name = data.name.ToLowerInvariant();

            if (name.Contains("shooter") ||
                name.Contains("archer"))
            {
                Play("ArcherDeath", 0.6f);
            }
            else if (name.Contains("soldier") ||
                     name.Contains("warrior"))
            {
                Play("WarriorDeath", 0.65f);
            }
            else if (name.Contains("drone"))
            {
                Play("DroneDeath", 0.55f);
            }
            else if (name.Contains("mutant") ||
                     name.Contains("golem"))
            {
                Play("GolemDeath", 0.8f);
            }
        }

        private void OnDestroy()
        {
            if (Instance != this)
                return;

            SceneManager.sceneLoaded -= OnSceneLoaded;

            Instance = null;
        }

#if UNITY_EDITOR

        [MenuItem("Arcane Towers/Install Audio System")]
        public static void Install()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            if (!AssetDatabase.IsValidFolder("Assets/Audio"))
            {
                Debug.LogError("Assets/Audio not found.");
                return;
            }

            string[] names =
            {
                "MenuMusic",
                "BattleMusic",
                "ArcherAttack",
                "WarriorAttack",
                "DroneAttack",
                "GolemAttack",
                "TowerAttack",
                "Fireball",
                "Heal",
                "BuildingDestroyed",
                "ButtonClick",
                "ButtonHover",
                "Victory",
                "Defeat",
                "ArcherDeath",
                "WarriorDeath",
                "DroneDeath",
                "GolemDeath",
                "UnitDeploy",
                "InvalidAction",
                "Countdown",
                "BattleStart"
            };

            var found =
                new Dictionary<string, AudioClip>(
                    StringComparer.OrdinalIgnoreCase);

            var guids = AssetDatabase.FindAssets(
                "t:AudioClip",
                new[] { "Assets/Audio" });

            foreach (string guid in guids)
            {
                string path =
                    AssetDatabase.GUIDToAssetPath(guid);

                var clip =
                    AssetDatabase.LoadAssetAtPath<AudioClip>(path);

                if (clip != null)
                    found[clip.name] = clip;
            }

            var selected = new List<AudioClip>();

            foreach (string name in names)
            {
                if (found.TryGetValue(name, out var clip))
                    selected.Add(clip);
                else
                    Debug.LogWarning("Missing audio: " + name);
            }

            if (selected.Count == 0)
            {
                Debug.LogError("No matching audio files.");
                return;
            }

            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            {
                AssetDatabase.CreateFolder(
                    "Assets", "Resources");
            }

            var obj = new GameObject("ArcaneAudio");

            var manager = obj.AddComponent<AudioManager>();

            manager.clips = selected.ToArray();

            PrefabUtility.SaveAsPrefabAsset(
                obj,
                "Assets/Resources/ArcaneAudio.prefab");

            DestroyImmediate(obj);

            AssetDatabase.SaveAssets();

            Debug.Log(
                "Audio installed: " +
                selected.Count + "/" + names.Length + " files.");
        }

#endif
    }
}