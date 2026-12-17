using UnityEngine;

namespace ArcaneTowers
{
    /// <summary>Самонавідний снаряд (стріла, куля, лазер дрона, постріл башти).
    /// Якщо ціль загинула дорогою — долітає до її останньої позиції без шкоди.</summary>
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private GameObject hitVfx;

        private Damageable target;
        private float damage;
        private float speed;
        private Vector2 lastKnown;

        public static void Spawn(Projectile prefab, Vector2 from, Damageable target, float damage, float speed)
        {
            Projectile p = Instantiate(prefab, from, Quaternion.identity);
            p.target = target;
            p.damage = damage;
            p.speed = speed;
            p.lastKnown = target.Position;
        }

        private void Update()
        {
            bool alive = target != null && !target.IsDead;
            if (alive) lastKnown = target.Position;

            Vector2 pos = transform.position;
            Vector2 toTarget = lastKnown - pos;
            float reach = alive ? target.BodyRadius * 0.6f : 0f;
            float step = speed * Time.deltaTime;

            if (toTarget.magnitude <= step + reach + 0.05f) { Hit(alive); return; }

            transform.position = pos + toTarget.normalized * step;
            float angle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void Hit(bool alive)
        {
            if (alive) target.TakeDamage(damage);
            if (hitVfx != null) Instantiate(hitVfx, lastKnown, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
