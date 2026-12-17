using System.Collections.Generic;
using UnityEngine;

namespace ArcaneTowers
{
    /// <summary>Кореневий компонент юніта: ініціалізація, анімація, сортування спрайта.
    /// Animator-параметри: bool IsMoving, bool FacingUp, trigger Attack, trigger Die.
    /// FacingUp = true для гравця (йде вгору, видно спину), false для ШІ (йде вниз).</summary>
    [RequireComponent(typeof(Damageable), typeof(UnitMovement), typeof(UnitCombat))]
    public class Unit : MonoBehaviour
    {
        private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        private static readonly int FacingUpHash = Animator.StringToHash("FacingUp");
        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int DieHash = Animator.StringToHash("Die");

        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private Animator animator;
        [SerializeField] private float despawnDelay = 1f;

        public UnitData Data { get; private set; }
        public Team Team { get; private set; }
        public Lane Lane { get; private set; }
        public Damageable Health { get; private set; }
        public UnitMovement Movement { get; private set; }
        public UnitCombat Combat { get; private set; }

        private void Awake()
        {
            Health = GetComponent<Damageable>();
            Movement = GetComponent<UnitMovement>();
            Combat = GetComponent<UnitCombat>();
            if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        public void Init(UnitData data, Team team, Lane lane, List<Vector2> route)
        {
            Data = data; Team = team; Lane = lane;

            Health.Init(team, data.layer, data.maxHP, data.bodyRadius);
            Health.Died += OnDied;
            Movement.Init(this, route);
            Combat.Init(this);

            TeamMarker.Attach(this);

            if (animator != null) animator.SetBool(FacingUpHash, team == Team.Player);
        }

        // ---- Хелпери для UnitMovement / UnitCombat ----
        public void SetMoving(bool moving) { if (animator != null) animator.SetBool(IsMovingHash, moving); }
        public void PlayAttack() { if (animator != null) animator.SetTrigger(AttackHash); }

        public void Face(Vector2 direction)
        {
            if (animator == null) return;

            if (direction.y > 0.15f)
            {
                animator.SetBool(FacingUpHash, true);
            }
            else if (direction.y < -0.15f)
            {
                animator.SetBool(FacingUpHash, false);
            }
        }

        // 2.5D-глибина: що нижче на екрані — то ближче до камери; повітряні юніти завжди зверху
        private void LateUpdate()
        {
            if (sprite == null || Data == null) return;
            int order = -Mathf.RoundToInt(transform.position.y * 100f);
            sprite.sortingOrder = Data.layer == UnitLayer.Air ? order + 10000 : order;
        }

        private void OnDied(Damageable _)
        {
            AudioManager.PlayUnitDeath(Data);

            Movement.enabled = false;
            Combat.enabled = false;

            if (animator != null)
                animator.SetTrigger(DieHash);

            Destroy(gameObject, despawnDelay);
        }
    }

    /// <summary>Створює юнітів на обраній дорозі.</summary>
    public static class UnitSpawner
    {
        public static void Spawn(UnitData data, Team team, Lane lane, Vector2 position)
        {
            var route = ArenaLayout.Instance.GetRoute(team, lane);
            for (int i = 0; i < data.spawnCount; i++)
            {
                float spread = data.spawnCount > 1 ? data.spawnSpread : 0.1f;
                Vector2 offset = Random.insideUnitCircle * spread;
                Unit unit = Object.Instantiate(data.prefab, position + offset, Quaternion.identity);
                unit.Init(data, team, lane, route);
            }
        }
    }
}
