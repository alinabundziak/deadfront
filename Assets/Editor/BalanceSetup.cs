using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;

namespace ArcaneTowers
{
    public static class BalanceSetup
    {
        [MenuItem("Arcane Towers/Apply Game Balance")]
        public static void ApplyBalance()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Stop Play mode first.");
                return;
            }

            var root = GameObject.Find("Prototype Arena");

            if (root == null)
            {
                Debug.LogError("Prototype Arena not found.");
                return;
            }

            var towers = root.GetComponentsInChildren<Tower>(true);

            if (towers.Length != 6)
            {
                Debug.LogError("Expected 6 towers.");
                return;
            }

            string[] names =
            {
                "Soldier", "Shooter", "Drone", "Mutant"
            };

            foreach (string name in names)
            {
                if (FindUnit(name) == null)
                {
                    Debug.LogError("Missing UnitData: " + name);
                    return;
                }
            }

            SetupUnit(
                "Soldier",
                hp: 550f,
                speed: 1.2f,
                damage: 75f,
                attackRange: 0.3f,
                detection: 1.8f,
                cooldown: 1.2f
            );

            SetupUnit(
                "Shooter",
                hp: 300f,
                speed: 1f,
                damage: 50f,
                attackRange: 3.2f,
                detection: 4.2f,
                cooldown: 1.4f
            );

            SetupUnit(
                "Drone",
                hp: 350f,
                speed: 1.4f,
                damage: 40f,
                attackRange: 1.6f,
                detection: 2.8f,
                cooldown: 1f
            );

            SetupUnit(
                "Mutant",
                hp: 1200f,
                speed: 0.45f,
                damage: 120f,
                attackRange: 0.4f,
                detection: 2.2f,
                cooldown: 2f
            );

            foreach (Tower tower in towers)
            {
                Undo.RecordObject(tower, "Game Balance");

                var serialized = new SerializedObject(tower);

                bool fortress = tower.IsFortress;

                serialized.FindProperty("maxHP").floatValue =
                    fortress ? 3400f : 1800f;

                serialized.FindProperty("attackRange").floatValue =
                    fortress ? 3.3f : 3.6f;

                serialized.FindProperty("damage").floatValue =
                    fortress ? 90f : 75f;

                serialized.FindProperty("attackCooldown").floatValue =
                    fortress ? 1.3f : 1.1f;

                serialized.ApplyModifiedProperties();

                EditorUtility.SetDirty(tower);
            }

            AssetDatabase.SaveAssets();

            EditorSceneManager.MarkSceneDirty(root.scene);

            Debug.Log("Game balance applied successfully!");
        }

        private static UnitData FindUnit(string name)
        {
            string path =
                "Assets/PrototypeGenerated/" + name + "Data.asset";

            var data =
                AssetDatabase.LoadAssetAtPath<UnitData>(path);

            if (data != null)
                return data;

            return AssetDatabase.FindAssets("t:UnitData")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p =>
                    System.IO.Path.GetFileNameWithoutExtension(p)
                    == name + "Data")
                .Select(p =>
                    AssetDatabase.LoadAssetAtPath<UnitData>(p))
                .FirstOrDefault();
        }

        private static void SetupUnit(
            string name,
            float hp,
            float speed,
            float damage,
            float attackRange,
            float detection,
            float cooldown)
        {
            var data = FindUnit(name);

            Undo.RecordObject(data, "Unit Balance");

            data.maxHP = hp;
            data.moveSpeed = speed;
            data.damage = damage;
            data.attackRange = attackRange;
            data.detectionRadius = detection;
            data.attackCooldown = cooldown;

            EditorUtility.SetDirty(data);

            Debug.Log(name + " balance updated.");
        }
    }
}