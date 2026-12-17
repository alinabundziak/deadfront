using UnityEngine;

namespace ArcaneTowers
{
    /// <summary>Карта (ScriptableObject). Create → ArcaneTowers → Card Data.
    /// Вогняна куля: Damage, amount=300, radius=2, buildingDamageMultiplier=0.4, impactDelay=0.6
    /// Лікування:    Heal,   amount=80 HP/сек, radius=2.5, duration=5</summary>
    [CreateAssetMenu(menuName = "ArcaneTowers/Card Data", fileName = "NewCard")]
    public class CardData : ScriptableObject
    {
        public string displayName = "Card";
        public Sprite icon;
        [Range(1, 10)] public int cost = 3;
        public CardType type = CardType.Unit;
        public AudioClip playSfx;

        [Header("Військо")]
        public UnitData unit;

        [Header("Заклинання")]
        public SpellKind spellKind = SpellKind.Damage;
        public SpellEffect spellPrefab;           // префаб з анімованим VFX + SpellEffect
        public float radius = 2f;
        public float amount = 300f;               // Damage: разова шкода; Heal: HP за секунду
        public float duration = 5f;               // лише Heal
        public float impactDelay = 0.6f;          // лише Damage: час "падіння" до вибуху
        public float buildingDamageMultiplier = 0.4f;
        public float vfxLifetime = 1.2f;
    }
}
