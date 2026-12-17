using UnityEngine;

namespace ArcaneTowers
{
    public class UnitCombat : MonoBehaviour
    {
        private const float RetargetInterval = 0.25f;

        private Unit unit;
        private UnitMovement movement;
        private Damageable target;

        private float cooldown;
        private float retargetTimer;

        public void Init(Unit owner)
        {
            unit = owner;
            movement = owner.Movement;
            retargetTimer = Random.value * RetargetInterval;
        }

        private void Update()
        {
            if (unit == null || GameManager.Instance == null)
                return;

            if (GameManager.Instance.State != MatchState.Playing)
            {
                unit.SetMoving(false);
                return;
            }

            UnitData d = unit.Data;

            cooldown -= Time.deltaTime;
            retargetTimer -= Time.deltaTime;

            if (target != null &&
                (target.IsDead ||
                 !target.isActiveAndEnabled ||
                 GetDistance(target) > d.detectionRadius))
            {
                target = null;
                retargetTimer = 0f;
            }

            if (target == null && retargetTimer <= 0f)
            {
                retargetTimer = RetargetInterval;

                target = TargetFinder.FindNearest(
                    transform.position,
                    d.detectionRadius,
                    unit.Team,
                    d.canTarget);
            }

            if (target == null)
            {
                unit.SetMoving(true);
                movement.FollowRoute();
                return;
            }

            float distance = GetDistance(target);

            if (distance <= d.attackRange)
            {
                unit.SetMoving(false);

                if (cooldown <= 0f)
                {
                    unit.Face(
                        target.Position -
                        (Vector2)transform.position);

                    cooldown = d.attackCooldown;

                    Attack(d);
                }
            }
            else
            {
                unit.SetMoving(true);

                movement.MoveTowards(
                    target.Position,
                    target.BodyRadius +
                    d.attackRange * 0.8f);
            }
        }

        private float GetDistance(Damageable enemy)
        {
            return Mathf.Max(
                0f,
                Vector2.Distance(
                    transform.position,
                    enemy.Position)
                - enemy.BodyRadius);
        }

        private void Attack(UnitData d)
        {
            if (target == null || target.IsDead)
                return;

            Debug.Log(
                $"{unit.Team} {d.name} attacks {target.name} | " +
                $"Distance: {Vector2.Distance(transform.position, target.Position):F2} | " +
                $"Edge distance: {GetDistance(target):F2} | " +
                $"Attack range: {d.attackRange}"
            );

            unit.PlayAttack();

            AudioManager.PlayUnitAttack(d);

            if (d.projectilePrefab != null)
            {
                Projectile.Spawn(
                    d.projectilePrefab,
                    transform.position,
                    target,
                    d.damage,
                    d.projectileSpeed);
            }
            else
            {
                target.TakeDamage(d.damage);
            }
        }
    }
}