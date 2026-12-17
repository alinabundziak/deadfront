using UnityEngine;

namespace ArcaneTowers
{
    /// <summary>Характеристики юніта (ScriptableObject). Create → ArcaneTowers → Unit Data.
    /// Орієнтовний баланс:  Воїн 600HP/80dmg/1.0s/range0.7/speed1.6 (Ground|Building)
    ///                      Лучник 280HP/55dmg/0.9s/range4.5/speed1.5 (Ground|Air|Building)
    ///                      Голем 2200HP/120dmg/1.5s/range0.9/speed0.9 (Building)
    ///                      Дрон 250HP/45dmg/0.8s/range1.5/speed2.4, layer=Air (Ground|Building)</summary>
    [CreateAssetMenu(menuName = "ArcaneTowers/Unit Data", fileName = "NewUnit")]
    public class UnitData : ScriptableObject
    {
        public string displayName = "Unit";
        public Unit prefab;                       // префаб: Unit + Damageable + UnitMovement + UnitCombat + SpriteRenderer + Animator

        [Header("Бій")]
        public float maxHP = 500f;
        public float damage = 60f;
        public float attackCooldown = 1f;
        public float attackRange = 0.8f;          // відстань до краю цілі
        public float detectionRadius = 3.5f;
        [Tooltip("Які цілі юніт може атакувати. Голем — лише Building. 'Наземні' = Ground + Building.")]
        public TargetMask canTarget = TargetMask.Ground | TargetMask.Building;
        public Projectile projectilePrefab;       // null = миттєва ближня атака
        public float projectileSpeed = 8f;

        [Header("Рух")]
        public UnitLayer layer = UnitLayer.Ground; // Air = дрон: летить напряму, ігнорує перешкоди
        public float moveSpeed = 1.5f;
        public float bodyRadius = 0.35f;

        [Header("Спавн")]
        public int spawnCount = 1;
        public float spawnSpread = 0.5f;
    }
}
