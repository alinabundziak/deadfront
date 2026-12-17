using System.Collections;
using UnityEngine;

namespace ArcaneTowers
{
    /// <summary>Вішається на префаб заклинання (анімований VFX). Логіка шкоди/лікування — тут.
    /// Fireball: через impactDelay б'є ворогів у радіусі (споруди — зі зниженим множником).
    /// Heal: кожні 0.5 с лікує союзні війська в радіусі протягом duration.</summary>
    public class SpellEffect : MonoBehaviour
    {
        private const float TickInterval = 0.5f;
        private CardData card;
        private Team team;

        public void Init(CardData data, Team owner)
        {
            card = data; team = owner;
            StartCoroutine(card.spellKind == SpellKind.Damage ? DamageRoutine() : HealRoutine());
        }

        private IEnumerator DamageRoutine()
        {
            yield return new WaitForSeconds(card.impactDelay);

            var victims = TargetFinder.GetInRadius(transform.position, card.radius,
                                                   d => d.Team != team);
            foreach (var v in victims)
            {
                float dmg = v.Layer == UnitLayer.Building ? card.amount * card.buildingDamageMultiplier
                                                          : card.amount;
                v.TakeDamage(dmg);
            }

            yield return new WaitForSeconds(Mathf.Max(0.1f, card.vfxLifetime - card.impactDelay));
            Destroy(gameObject);
        }

        private IEnumerator HealRoutine()
        {
            float elapsed = 0f;
            while (elapsed < card.duration)
            {
                var allies = TargetFinder.GetInRadius(transform.position, card.radius,
                                                      d => d.Team == team && d.Layer != UnitLayer.Building);
                foreach (var a in allies) a.Heal(card.amount * TickInterval);

                yield return new WaitForSeconds(TickInterval);
                elapsed += TickInterval;
            }
            Destroy(gameObject, 0.4f);
        }
    }
}
