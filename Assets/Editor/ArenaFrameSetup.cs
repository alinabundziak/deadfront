using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace ArcaneTowers
{
    public static class ArenaFrameSetup
    {
        [MenuItem("Arcane Towers/Install Arena Frame")]
        public static void Install()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            var arena = GameObject.Find("Prototype Arena");

            if (arena == null)
            {
                Debug.LogError("Open Arena scene first.");
                return;
            }

            var ground = arena.transform.Find("Ground");

            if (ground == null)
            {
                Debug.LogError("Ground not found.");
                return;
            }

            var groundRenderer =
                ground.GetComponent<SpriteRenderer>();

            if (groundRenderer == null ||
                groundRenderer.sprite == null)
            {
                Debug.LogError("Ground sprite not found.");
                return;
            }

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(
                "Assets/Sprites/UI/ArenaFrame.png");

            if (sprite == null)
            {
                Debug.LogError("ArenaFrame.png not found.");
                return;
            }

            var existing =
                arena.transform.Find("Arena Frame");

            GameObject frame;

            if (existing != null)
            {
                frame = existing.gameObject;
            }
            else
            {
                frame = new GameObject("Arena Frame");

                Undo.RegisterCreatedObjectUndo(
                    frame, "Create Arena Frame");

                frame.transform.SetParent(
                    arena.transform, false);
            }

            var renderer =
                frame.GetComponent<SpriteRenderer>();

            if (renderer == null)
                renderer = Undo.AddComponent<SpriteRenderer>(frame);

            Undo.RecordObject(renderer, "Arena Frame Sprite");
            Undo.RecordObject(frame.transform, "Arena Frame Size");

            renderer.sprite = sprite;
            renderer.color = Color.white;

            renderer.sortingLayerID =
                groundRenderer.sortingLayerID;

            renderer.sortingOrder =
                groundRenderer.sortingOrder + 1;

            renderer.sharedMaterial =
                groundRenderer.sharedMaterial;

            Bounds bounds = groundRenderer.bounds;

            float width = bounds.size.x * 1.24f;
            float height = bounds.size.y * 1.22f;

            Vector3 parentScale = arena.transform.lossyScale;

            frame.transform.localRotation = Quaternion.identity;

            frame.transform.localScale = new Vector3(
                width / (sprite.bounds.size.x * parentScale.x),
                height / (sprite.bounds.size.y * parentScale.y),
                1f);

            frame.transform.position = bounds.center;

            EditorUtility.SetDirty(renderer);

            EditorSceneManager.MarkSceneDirty(arena.scene);

            Debug.Log("Arena frame installed successfully!");
        }
    }
}