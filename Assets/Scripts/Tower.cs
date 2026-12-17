using System;
using UnityEngine;

namespace ArcaneTowers
{
    /// <summary>Захисна башта або головна фортеця: автоматично стріляє по найближчому ворогові
    /// (наземному чи повітряному) в радіусі дії.
    /// Рекомендовано — Башта: 1500 HP, 60 dmg, 0.9 с, range 6.  Фортеця: 3000 HP, 90 dmg, 1.0 с, range 7.</summary>
    [RequireComponent(typeof(Damageable))]
    public class Tower : MonoBehaviour
    {
        public static event Action<Tower> Destroyed;

        [Header("Ідентичність")]
        [SerializeField] private Team team;
        [SerializeField] private Lane lane;                 // для фортеці ігнорується
        [SerializeField] private bool isFortress;

        [Header("Параметри")]
        [SerializeField] private float maxHP = 1500f;
        [SerializeField] private float bodyRadius = 1f;
        [SerializeField] private float attackRange = 6f;
        [SerializeField] private float damage = 60f;
        [SerializeField] private float attackCooldown = 0.9f;

        [Header("Візуал")]
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private Transform muzzle;
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private Sprite destroyedSprite;
        [SerializeField] private GameObject destroyVfx;

        public Team Team => team;
        public Lane Lane => lane;
        public bool IsFortress => isFortress;
        public Damageable Health { get; private set; }

        private Damageable target;
        private float cooldown;
        private float retargetTimer;

        private void Awake()
        {
            Health = GetComponent<Damageable>();
            Health.Init(team, UnitLayer.Building, maxHP, bodyRadius);
            Health.Died += OnDied;
            if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
        }

        private void Update()
        {
            if (Health.IsDead || GameManager.Instance.State != MatchState.Playing) return;

            cooldown -= Time.deltaTime;
            retargetTimer -= Time.deltaTime;

            if (retargetTimer <= 0f || target == null || target.IsDead)
            {
                retargetTimer = 0.2f;
                target = TargetFinder.FindNearest(transform.position, attackRange, team,
                                                  TargetMask.Ground | TargetMask.Air);
            }

            if (target != null && cooldown <= 0f)
            {
                cooldown = attackCooldown;
                AudioManager.Play("TowerAttack", 0.55f);
                Vector2 from = muzzle != null ? (Vector2)muzzle.position : (Vector2)transform.position;
                if (projectilePrefab != null) Projectile.Spawn(projectilePrefab, from, target, damage, 10f);
                else target.TakeDamage(damage);
            }
        }

        private void OnDied(Damageable _)
        {
            if (sprite != null && destroyedSprite != null) sprite.sprite = destroyedSprite;
            if (destroyVfx != null) Instantiate(destroyVfx, transform.position, Quaternion.identity);
            Destroyed?.Invoke(this);   // GameManager рахує башти / завершує матч
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
