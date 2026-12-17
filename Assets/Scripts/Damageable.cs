using System;
using System.Collections.Generic;
using UnityEngine;

namespace ArcaneTowers
{
    /// <summary>HP + команда + шар. Є і в юнітів, і в башт. Усі екземпляри зберігаються в статичному реєстрі,
    /// тому пошук цілей не потребує фізики/колайдерів.</summary>
    public class Damageable : MonoBehaviour
    {
        public static readonly List<Damageable> All = new List<Damageable>();

        public Team Team { get; private set; }
        public UnitLayer Layer { get; private set; }
        public float MaxHP { get; private set; }
        public float CurrentHP { get; private set; }
        public float BodyRadius { get; private set; }
        public bool IsDead => CurrentHP <= 0f;
        [SerializeField]
        private Vector2 targetOffset = Vector2.zero;

        public Vector2 Position =>
            transform.TransformPoint((Vector3)targetOffset);

        public event Action<Damageable> Died;
        public event Action<float, float> HealthChanged;   // (current, max)

        private void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        private void OnDisable() { All.Remove(this); }

        public void Init(Team team, UnitLayer layer, float maxHp, float bodyRadius)
        {
            Team = team; Layer = layer; MaxHP = maxHp; CurrentHP = maxHp; BodyRadius = bodyRadius;
            HealthChanged?.Invoke(CurrentHP, MaxHP);
        }

        public void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f)
                return;

            float previousHP = CurrentHP;

            CurrentHP = Mathf.Max(
                0f, CurrentHP - amount);

            MatchStatistics.RecordDamage(
                this, previousHP - CurrentHP);

            HealthChanged?.Invoke(CurrentHP, MaxHP);

            if (IsDead)
            {
                if (Layer == UnitLayer.Building)
                {
                    AudioManager.Play(
                        "BuildingDestroyed", 0.9f);
                }

                Died?.Invoke(this);
            }
        }

        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f)
                return;

            float previousHP = CurrentHP;

            CurrentHP = Mathf.Min(
                MaxHP, CurrentHP + amount);

            MatchStatistics.RecordHealing(
                Team, CurrentHP - previousHP);

            HealthChanged?.Invoke(CurrentHP, MaxHP);
        }
    }

    /// <summary>Пошук цілей. Відстань рахується до краю цілі (центр мінус BodyRadius).</summary>
    public static class TargetFinder
    {
        public static Damageable FindNearest(Vector2 from, float radius, Team attacker, TargetMask mask)
        {
            Damageable best = null;
            float bestDist = float.MaxValue;
            for (int i = 0; i < Damageable.All.Count; i++)
            {
                var d = Damageable.All[i];
                if (d.IsDead || d.Team == attacker || !mask.Allows(d.Layer)) continue;
                float dist = Vector2.Distance(from, d.Position) - d.BodyRadius;
                if (dist <= radius && dist < bestDist) { bestDist = dist; best = d; }
            }
            return best;
        }

        public static List<Damageable> GetInRadius(Vector2 center, float radius, Predicate<Damageable> filter)
        {
            var result = new List<Damageable>();
            foreach (var d in Damageable.All)
                if (!d.IsDead && Vector2.Distance(center, d.Position) - d.BodyRadius <= radius && filter(d))
                    result.Add(d);
            return result;
        }
    }
}
