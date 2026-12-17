using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

namespace ArcaneTowers
{
    public static class EffectsSetup
    {
        private const string Output =
            "Assets/Animations/Effects";

        [MenuItem("Arcane Towers/Setup Spell Effects")]
        public static void Setup()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Stop Play mode first.");
                return;
            }

            try
            {
                Validate("Fireball");
                Validate("Heal");

                if (!AssetDatabase.IsValidFolder(
                    "Assets/Animations"))
                {
                    AssetDatabase.CreateFolder(
                        "Assets", "Animations");
                }

                if (!AssetDatabase.IsValidFolder(Output))
                {
                    AssetDatabase.CreateFolder(
                        "Assets/Animations", "Effects");
                }

                SetupEffect("Fireball", false, 2f);
                SetupEffect("Heal", true, 2.5f);

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                Debug.Log("Spell effects installed successfully!");
            }
            catch (Exception e)
            {
                Debug.LogError(e.Message);
            }
        }

        private static Sprite[] GetFrames(string name)
        {
            string path =
                $"Assets/Sprites/Effects/{name}.png";

            return AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .OrderBy(s => s.rect.x)
                .ToArray();
        }

        private static void Validate(string name)
        {
            if (GetFrames(name).Length != 4)
            {
                throw new Exception(
                    name + ".png must contain exactly 4 sliced sprites."
                );
            }

            string path =
                $"Assets/PrototypeGenerated/{name}Effect.prefab";

            var prefab =
                AssetDatabase.LoadAssetAtPath<GameObject>(path);

            if (prefab == null)
            {
                throw new Exception("Missing prefab: " + path);
            }

            var area = prefab.transform.Find("Area");

            if (area == null ||
                area.GetComponent<SpriteRenderer>() == null)
            {
                throw new Exception(
                    name + "Effect: Area sprite not found."
                );
            }
        }

        private static void SetupEffect(
            string name,
            bool loop,
            float radius)
        {
            Sprite[] frames = GetFrames(name);

            float frameDuration = 0.3f;

            // Створення Animation Clip.
            string clipPath =
                $"{Output}/{name}.anim";

            var clip =
                AssetDatabase.LoadAssetAtPath<AnimationClip>(
                    clipPath);

            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, clipPath);
            }

            clip.frameRate = 10f;

            var keys =
                new ObjectReferenceKeyframe[5];

            for (int i = 0; i < 4; i++)
            {
                keys[i] = new ObjectReferenceKeyframe
                {
                    time = i * frameDuration,
                    value = frames[i]
                };
            }

            keys[4] = new ObjectReferenceKeyframe
            {
                time = 4 * frameDuration,
                value = frames[3]
            };

            AnimationUtility.SetObjectReferenceCurve(
                clip,
                EditorCurveBinding.PPtrCurve(
                    "",
                    typeof(SpriteRenderer),
                    "m_Sprite"
                ),
                keys
            );

            var settings =
                AnimationUtility.GetAnimationClipSettings(clip);

            settings.loopTime = loop;

            AnimationUtility.SetAnimationClipSettings(
                clip, settings);

            EditorUtility.SetDirty(clip);

            // Створення Animator Controller.
            string controllerPath =
                $"{Output}/{name}.controller";

            var controller =
                AssetDatabase.LoadAssetAtPath<AnimatorController>(
                    controllerPath);

            if (controller == null)
            {
                controller = AnimatorController
                    .CreateAnimatorControllerAtPath(
                        controllerPath);
            }

            var machine =
                controller.layers[0].stateMachine;

            foreach (var state in machine.states)
            {
                machine.RemoveState(state.state);
            }

            var effectState =
                machine.AddState(name);

            effectState.motion = clip;

            machine.defaultState = effectState;

            EditorUtility.SetDirty(machine);
            EditorUtility.SetDirty(controller);

            // Підключення до готового префаба.
            string prefabPath =
                $"Assets/PrototypeGenerated/{name}Effect.prefab";

            var root =
                PrefabUtility.LoadPrefabContents(prefabPath);

            try
            {
                var area = root.transform.Find("Area");

                var renderer =
                    area.GetComponent<SpriteRenderer>();

                renderer.sprite = frames[0];
                renderer.color = Color.white;
                renderer.sortingOrder = 12000;

                float maxDimension = frames.Max(s =>
                    Mathf.Max(
                        s.bounds.size.x,
                        s.bounds.size.y
                    )
                );

                float scale =
                    radius * 2f /
                    Mathf.Max(0.01f, maxDimension);

                area.localScale =
                    new Vector3(scale, scale, 1f);

                area.localPosition = Vector3.zero;

                var animator =
                    area.GetComponent<Animator>();

                if (animator == null)
                {
                    animator =
                        area.gameObject.AddComponent<Animator>();
                }

                animator.runtimeAnimatorController =
                    controller;

                animator.applyRootMotion = false;

                animator.cullingMode =
                    AnimatorCullingMode.AlwaysAnimate;

                PrefabUtility.SaveAsPrefabAsset(
                    root, prefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            Debug.Log(name + " effect ready!");
        }
    }
}