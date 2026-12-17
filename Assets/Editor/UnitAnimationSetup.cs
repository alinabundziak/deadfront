using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace ArcaneTowers
{
    public static class UnitAnimationSetup
    {
        static readonly string[] Names =
        {
            "WalkUp",
            "WalkDown",
            "AttackUp",
            "AttackDown",
            "Death"
        };

        [MenuItem("Arcane Towers/Setup Archer Animations")]
        public static void Setup()
        {
            Install("Archer", "Shooter", 1.5f);
        }

        [MenuItem("Arcane Towers/Setup Warrior Animations")]
        public static void Warrior()
        {
            Install("Warrior", "Soldier", 1.5f);
        }

        [MenuItem("Arcane Towers/Setup Drone Animations")]
        public static void Drone()
        {
            Install("Drone", "Drone", 1.3f);
        }

        [MenuItem("Arcane Towers/Setup Golem Animations")]
        public static void Golem()
        {
            Install("Golem", "Mutant", 2.2f);
        }

        [MenuItem("Arcane Towers/Setup All Unit Animations")]
        public static void All()
        {
            Setup();
            Warrior();
            Drone();
            Golem();
        }

        static void Install(
            string name,
            string prefabName,
            float height)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Stop Play mode first.");
                return;
            }

            string source =
                $"Assets/Sprites/Units/{name}/Blue/{name}_Blue_";

            string output =
                $"Assets/Animations/{name}Blue";

            string prefab =
                $"Assets/PrototypeGenerated/{prefabName}.prefab";

            try
            {
                var asset =
                    AssetDatabase.LoadAssetAtPath<GameObject>(prefab);

                if (asset == null ||
                    asset.GetComponent<Unit>() == null ||
                    asset.transform.Find("Body")
                        ?.GetComponent<SpriteRenderer>() == null)
                {
                    throw new Exception(
                        "Missing prefab, Unit or Body: " + prefab);
                }

                // Перевірка всіх PNG.
                foreach (string n in Names)
                {
                    string file = source + n + ".png";

                    if (!(AssetImporter.GetAtPath(file)
                        is TextureImporter))
                    {
                        throw new Exception(
                            "Missing PNG: " + file);
                    }
                }

                // Автоматична нарізка спрайтів.
                var frames = Names.Select(n =>
                    LoadFrames(source + n + ".png")
                ).ToArray();

                // Створення папок.
                if (!AssetDatabase.IsValidFolder(
                    "Assets/Animations"))
                {
                    AssetDatabase.CreateFolder(
                        "Assets", "Animations");
                }

                if (!AssetDatabase.IsValidFolder(output))
                {
                    AssetDatabase.CreateFolder(
                        "Assets/Animations", name + "Blue");
                }

                // Створення анімацій.
                var clips = Names.Select((n, i) =>
                    Clip(
                        output,
                        n,
                        frames[i],
                        i < 2,
                        i < 2 ? 7f : i == 4 ? 5f : 8f
                    )
                ).ToArray();

                var idleUp = Clip(
                    output,
                    "IdleUp",
                    new[] { frames[0][0] },
                    true,
                    1f
                );

                var idleDown = Clip(
                    output,
                    "IdleDown",
                    new[] { frames[1][0] },
                    true,
                    1f
                );

                string path =
                    $"{output}/{name}Blue.controller";

                var controller =
                    AssetDatabase.LoadAssetAtPath
                        <AnimatorController>(path);

                // Створення або оновлення Controller.
                if (controller == null)
                {
                    controller = AnimatorController
                        .CreateAnimatorControllerAtPath(path);
                }
                else
                {
                    var machine =
                        controller.layers[0].stateMachine;

                    foreach (var t in machine.anyStateTransitions)
                    {
                        machine.RemoveAnyStateTransition(t);
                    }

                    foreach (var s in machine.states)
                    {
                        machine.RemoveState(s.state);
                    }

                    for (int i =
                        controller.parameters.Length - 1;
                        i >= 0; i--)
                    {
                        controller.RemoveParameter(i);
                    }
                }

                // Параметри Animator.
                controller.AddParameter(
                    "IsMoving",
                    AnimatorControllerParameterType.Bool);

                controller.AddParameter(
                    "FacingUp",
                    AnimatorControllerParameterType.Bool);

                controller.AddParameter(
                    "Attack",
                    AnimatorControllerParameterType.Trigger);

                controller.AddParameter(
                    "Die",
                    AnimatorControllerParameterType.Trigger);

                var sm = controller.layers[0].stateMachine;

                // Стани Animator.
                var idleU = State(
                    sm, "IdleUp", idleUp, 300, 0);

                var idleD = State(
                    sm, "IdleDown", idleDown, 600, 0);

                var walkU = State(
                    sm, "WalkUp", clips[0], 300, 130);

                var walkD = State(
                    sm, "WalkDown", clips[1], 600, 130);

                var attackU = State(
                    sm, "AttackUp", clips[2], 300, 260);

                var attackD = State(
                    sm, "AttackDown", clips[3], 600, 260);

                var death = State(
                    sm, "Death", clips[4], 450, 420);

                sm.defaultState = idleU;

                var locomotion = new[]
                {
                    idleU, idleD, walkU, walkD
                };

                // Атака має пріоритет над рухом.
                foreach (var from in locomotion)
                {
                    AddAttack(from, attackU, true);
                    AddAttack(from, attackD, false);

                    for (int i = 0; i < 4; i++)
                    {
                        if (from == locomotion[i])
                            continue;

                        AddLocomotion(
                            from,
                            locomotion[i],
                            i,
                            false
                        );
                    }
                }

                // Повернення після завершення атаки.
                foreach (var from in new[]
                    { attackU, attackD })
                {
                    for (int i = 0; i < 4; i++)
                    {
                        AddLocomotion(
                            from,
                            locomotion[i],
                            i,
                            true
                        );
                    }
                }

                // Анімація смерті.
                var die = sm.AddAnyStateTransition(death);

                Configure(die, false);

                die.AddCondition(
                    AnimatorConditionMode.If,
                    0,
                    "Die"
                );

                EditorUtility.SetDirty(sm);
                EditorUtility.SetDirty(controller);

                // Підключення до префаба.
                var root =
                    PrefabUtility.LoadPrefabContents(prefab);

                try
                {
                    var body = root.transform.Find("Body");

                    var sr =
                        body.GetComponent<SpriteRenderer>();

                    var unit =
                        root.GetComponent<Unit>();

                    var anim =
                        body.GetComponent<Animator>();

                    bool firstSetup = anim == null;

                    if (anim == null)
                    {
                        anim = body.gameObject
                            .AddComponent<Animator>();
                    }

                    anim.runtimeAnimatorController =
                        controller;

                    anim.applyRootMotion = false;

                    anim.cullingMode =
                        AnimatorCullingMode.AlwaysAnimate;

                    sr.sprite = frames[0][0];
                    sr.color = Color.white;
                    sr.flipX = false;

                    // Масштаб лише під час першого
                    // налаштування персонажа.
                    if (firstSetup)
                    {
                        float scale =
                            height / Mathf.Max(
                                0.01f,
                                frames[0][0].bounds.size.y
                            );

                        body.localScale =
                            new Vector3(scale, scale, 1);

                        body.localPosition =
                            new Vector3(0, -0.25f, 0);
                    }

                    var so = new SerializedObject(unit);

                    so.FindProperty("sprite")
                        .objectReferenceValue = sr;

                    so.FindProperty("animator")
                        .objectReferenceValue = anim;

                    so.ApplyModifiedPropertiesWithoutUndo();

                    PrefabUtility.SaveAsPrefabAsset(
                        root, prefab);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }

                AssetDatabase.SaveAssets();

                Debug.Log(
                    name + ": animations installed successfully."
                );
            }
            catch (Exception e)
            {
                Debug.LogError(name + ": " + e);
            }
        }

        // Автоматичний імпорт та нарізання PNG.
        static Sprite[] LoadFrames(string path)
        {
            var sprites = ReadFrames(path);

            // Не перенарізаємо вже готові спрайти.
            if (sprites.Length == 4)
                return sprites;

            var importer =
                (TextureImporter)AssetImporter.GetAtPath(path);

            importer.textureType =
                TextureImporterType.Sprite;

            importer.spriteImportMode =
                SpriteImportMode.Multiple;

            importer.spritePixelsPerUnit = 100;

            importer.alphaIsTransparency = true;

            importer.filterMode = FilterMode.Point;

            importer.textureCompression =
                TextureImporterCompression.Uncompressed;

            importer.mipmapEnabled = false;

            importer.npotScale =
                TextureImporterNPOTScale.None;

            importer.maxTextureSize = 4096;

            var textureSettings =
                new TextureImporterSettings();

            importer.ReadTextureSettings(textureSettings);

            textureSettings.spriteMeshType =
                SpriteMeshType.FullRect;

            textureSettings.spriteGenerateFallbackPhysicsShape =
                false;

            importer.SetTextureSettings(textureSettings);

            importer.SaveAndReimport();

            importer =
                (TextureImporter)AssetImporter.GetAtPath(path);

            importer.GetSourceTextureWidthAndHeight(
                out int width,
                out int height
            );

            var factories =
                new SpriteDataProviderFactories();

            factories.Init();

            var provider = factories
                .GetSpriteEditorDataProviderFromObject(importer);

            if (provider == null)
            {
                throw new Exception(
                    "Sprite Editor provider unavailable: " + path);
            }

            provider.InitSpriteEditorDataProvider();

            var rects = new SpriteRect[4];

            for (int i = 0; i < 4; i++)
            {
                int x0 = i * width / 4;

                int x1 = (i + 1) * width / 4;

                rects[i] = new SpriteRect
                {
                    name =
                        Path.GetFileNameWithoutExtension(path)
                        + "_" + i,

                    rect = new Rect(
                        x0,
                        0,
                        x1 - x0,
                        height
                    ),

                    alignment =
                        SpriteAlignment.BottomCenter,

                    pivot = new Vector2(0.5f, 0f),

                    spriteID = UnityEngine.GUID.Generate()
                };
            }

            provider.SetSpriteRects(rects);

            var ids = provider.GetDataProvider
                <ISpriteNameFileIdDataProvider>();

            if (ids != null)
            {
                ids.SetNameFileIdPairs(
                    rects.Select(r =>
                        new SpriteNameFileIdPair(
                            r.name,
                            r.spriteID
                        )
                    ).ToArray()
                );
            }

            provider.Apply();

            importer.SaveAndReimport();

            sprites = ReadFrames(path);

            if (sprites.Length != 4)
            {
                throw new Exception(
                    "Expected exactly 4 sprites: " + path);
            }

            return sprites;
        }

        // Завантаження кадрів зліва направо.
        static Sprite[] ReadFrames(string path)
        {
            return AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .OrderBy(s => s.rect.x)
                .ToArray();
        }

        // Створення Animation Clip.
        static AnimationClip Clip(
            string output,
            string name,
            Sprite[] frames,
            bool loop,
            float fps)
        {
            string path =
                output + "/" + name + ".anim";

            var clip =
                AssetDatabase.LoadAssetAtPath
                    <AnimationClip>(path);

            if (clip == null)
            {
                clip = new AnimationClip();

                AssetDatabase.CreateAsset(clip, path);
            }

            clip.frameRate = fps;

            var keys =
                new ObjectReferenceKeyframe[
                    frames.Length + 1];

            for (int i = 0; i < frames.Length; i++)
            {
                keys[i] = new ObjectReferenceKeyframe
                {
                    time = i / fps,
                    value = frames[i]
                };
            }

            keys[frames.Length] =
                new ObjectReferenceKeyframe
                {
                    time = frames.Length / fps,
                    value = frames[frames.Length - 1]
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

            return clip;
        }

        // Створення станів Animator.
        static AnimatorState State(
            AnimatorStateMachine sm,
            string name,
            Motion motion,
            float x,
            float y)
        {
            var state = sm.AddState(
                name,
                new Vector3(x, y, 0)
            );

            state.motion = motion;

            return state;
        }

        // Налаштування переходів.
        static void Configure(
            AnimatorStateTransition t,
            bool exit)
        {
            t.hasExitTime = exit;
            t.exitTime = 1f;
            t.hasFixedDuration = true;
            t.duration = 0f;
            t.canTransitionToSelf = false;

            t.interruptionSource =
                TransitionInterruptionSource.None;
        }

        // Перехід до атаки.
        static void AddAttack(
            AnimatorState from,
            AnimatorState to,
            bool up)
        {
            var t = from.AddTransition(to);

            Configure(t, false);

            t.AddCondition(
                AnimatorConditionMode.If,
                0,
                "Attack"
            );

            t.AddCondition(
                up
                    ? AnimatorConditionMode.If
                    : AnimatorConditionMode.IfNot,
                0,
                "FacingUp"
            );
        }

        // Перехід до руху або спокою.
        static void AddLocomotion(
            AnimatorState from,
            AnimatorState to,
            int i,
            bool exit)
        {
            var t = from.AddTransition(to);

            Configure(t, exit);

            t.AddCondition(
                i >= 2
                    ? AnimatorConditionMode.If
                    : AnimatorConditionMode.IfNot,
                0,
                "IsMoving"
            );

            t.AddCondition(
                i % 2 == 0
                    ? AnimatorConditionMode.If
                    : AnimatorConditionMode.IfNot,
                0,
                "FacingUp"
            );
        }
    }
}