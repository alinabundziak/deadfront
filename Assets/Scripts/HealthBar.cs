using UnityEngine;

namespace ArcaneTowers
{
    /// <summary>World-space смуга HP над юнітом/баштою.
    /// Структура: HealthBar (цей скрипт) → дочірній root → Fill (SpriteRenderer, pivot ліворуч).
    /// root МАЄ бути окремим дочірнім об'єктом: інакше SetActive вимкне сам компонент.</summary>
    public class HealthBar : MonoBehaviour
    {
        [SerializeField] private Damageable target;       // якщо порожньо — береться з батьків
        [SerializeField] private GameObject root;
        [SerializeField] private Transform fill;
        [SerializeField] private SpriteRenderer fillRenderer;
        [SerializeField] private bool hideWhenFull = true;   // true — юніти, false — башти
        [SerializeField] private Color playerColor = new Color(0.3f, 0.65f, 1f);
        [SerializeField] private Color aiColor = new Color(0.9f, 0.25f, 0.2f);

        private void Awake() { if (target == null) target = GetComponentInParent<Damageable>(); }
        private void OnEnable() { target.HealthChanged += Refresh; }
        private void OnDisable() { if (target != null) target.HealthChanged -= Refresh; }
        private void Start() { Refresh(target.CurrentHP, target.MaxHP); }

        private void Refresh(float current, float max)
        {
            float k = max > 0f ? current / max : 0f;
            fill.localScale = new Vector3(k, 1f, 1f);
            fillRenderer.color = target.Team == Team.Player ? playerColor : aiColor;
            root.SetActive(k > 0f && !(hideWhenFull && k >= 0.999f));
        }
    }
}
