using UnityEngine;

namespace ArcaneTowers
{
    [RequireComponent(typeof(Damageable))]
    public class BuildingVisual : MonoBehaviour
    {
        public SpriteRenderer body;
        public Sprite intact, damaged, destroyed;
        public Vector2 maxSize = new Vector2(1.8f, 2.2f);

        private Damageable health;

        private void Awake()
        {
            health = GetComponent<Damageable>();
        }

        private void OnEnable()
        {
            health.HealthChanged += Refresh;
        }

        private void OnDisable()
        {
            health.HealthChanged -= Refresh;
        }

        private void Start()
        {
            Refresh(health.CurrentHP, health.MaxHP);
        }

        private void Refresh(float current, float max)
        {
            if (max <= 0) return;

            Show(current <= 0
                ? destroyed
                : current <= max * 0.5f
                    ? damaged
                    : intact);
        }

        public void Show(Sprite image)
        {
            if (body == null || image == null) return;

            body.sprite = image;
            body.color = Color.white;
        }
    }
}