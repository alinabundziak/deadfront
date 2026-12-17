using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using ArcaneTowers;
using System.Collections.Generic;

public static class BuildingSetup
{
    [MenuItem("Arcane Towers/Apply Building Sprites")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogError("Stop Play mode first."); return; }
        var root = GameObject.Find("Prototype Arena");
        if (root == null) { Debug.LogError("Prototype Arena not found."); return; }
        var towers = root.GetComponentsInChildren<Tower>(true);
        if (towers.Length != 6) { Debug.LogError("Expected six towers."); return; }
        var sprites = new Dictionary<string, Sprite>();
        foreach (string prefix in new[]{"Blue", "Red", "bluesmall", "redsmall"})
            for (int i = 1; i <= 3; i++)
            {
                string name = prefix + i;
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Buildings/" + name + ".png");
                if (sprite == null) { Debug.LogError("Missing sprite: " + name); return; }
                sprites.Add(name, sprite);
            }
        foreach (var tower in towers)
            if (tower.transform.Find("Body")?.GetComponent<SpriteRenderer>() == null)
            { Debug.LogError("Missing Body: " + tower.name); return; }
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Apply Building Sprites");
        foreach (var tower in towers)
        {
            bool player = tower.Team == Team.Player;
            string prefix = tower.IsFortress ? (player ? "Blue" : "Red") : (player ? "bluesmall" : "redsmall");
            var body = tower.transform.Find("Body").GetComponent<SpriteRenderer>();
            var visual = tower.GetComponent<BuildingVisual>();
            if (visual == null) visual = Undo.AddComponent<BuildingVisual>(tower.gameObject);
            Undo.RecordObjects(new Object[]{visual, body, body.transform, tower}, "Building graphics");
            visual.body = body;
            visual.intact = sprites[prefix + "1"];
            visual.damaged = sprites[prefix + "2"];
            visual.destroyed = sprites[prefix + "3"];
            visual.maxSize = tower.IsFortress ? new Vector2(3.1f, 2.4f) : new Vector2(1.65f, 2.1f);
            visual.Show(visual.intact);
            var so = new SerializedObject(tower);
            so.FindProperty("destroyedSprite").objectReferenceValue = visual.destroyed;
            so.ApplyModifiedProperties();
            var bar = tower.transform.Find("HealthBar");
            if (bar != null) { Undo.RecordObject(bar, "Health bar"); var p = bar.localPosition; p.y = visual.maxSize.y * 0.5f + 0.15f; bar.localPosition = p; }
            EditorUtility.SetDirty(visual);
        }
        Undo.CollapseUndoOperations(group);
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Building graphics applied to all six towers. Save the scene and test Play.");
    }
}
