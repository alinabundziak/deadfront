using UnityEngine;

namespace ArcaneTowers
{
    public class AIController : MonoBehaviour
    {
        [SerializeField] private CardSystem cards;

        [SerializeField]
        private Vector2 thinkInterval =
            new Vector2(2.5f, 4.5f);

        [SerializeField]
        private float firstMoveDelay = 5f;

        [SerializeField, Range(0f, 1f)]
        private float tacticalChance = 0.7f;

        [SerializeField, Range(0f, 1f)]
        private float saveEnergyChance = 0.4f;

        private float timer;

        private void Start()
        {
            timer = firstMoveDelay;
        }

        private void Update()
        {
            var gm = GameManager.Instance;

            if (gm == null ||
                gm.State != MatchState.Playing ||
                cards == null ||
                ArenaLayout.Instance == null)
                return;

            timer -= Time.deltaTime;

            if (timer > 0f)
                return;

            timer = Random.Range(
                thinkInterval.x,
                thinkInterval.y);

            Think();
        }

        private void Think()
        {
            var energy = cards.Energy;
            var deck = cards.Deck;

            if (energy == null || deck == null)
                return;

            bool expensiveCardAvailable = false;

            for (int i = 0; i < DeckManager.HandSize; i++)
            {
                var card = deck.GetHandCard(i);

                if (card != null &&
                    card.cost >= 5 &&
                    !energy.CanAfford(card.cost))
                {
                    expensiveCardAvailable = true;
                    break;
                }
            }

            if (expensiveCardAvailable &&
                Random.value < saveEnergyChance &&
                LaneThreat(Lane.Left, true) <= 0f &&
                LaneThreat(Lane.Right, true) <= 0f)
                return;

            int bestIndex = -1;
            float bestScore = 0f;
            Vector2 bestPos = Vector2.zero;

            for (int i = 0; i < DeckManager.HandSize; i++)
            {
                var card = deck.GetHandCard(i);

                if (card == null ||
                    !energy.CanAfford(card.cost))
                    continue;

                float score = ScoreCard(
                    card, out Vector2 pos);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestIndex = i;
                    bestPos = pos;
                }
            }

            if (bestIndex >= 0)
                cards.TryPlayCard(bestIndex, bestPos);
        }

        private float ScoreCard(
            CardData card, out Vector2 pos)
        {
            pos = Vector2.zero;

            if (card.type == CardType.Spell)
                return ScoreSpell(card, out pos);

            if (card.unit == null)
                return 0f;

            Lane lane = ChooseLane();

            if (!ArenaLayout.Instance.TryGetRandomSpawnPoint(
                cards.Team, lane, card.unit, out pos))
            {
                return 0f;
            }

            float score = Random.Range(0.4f, 1f);

            float threat = LaneThreat(lane);

            float counterThreat = LaneThreat(
                lane, false, card.unit.canTarget);

            if (cards.Energy.Current >= 9f)
                score += 0.6f;

            if (card.unit.canTarget == TargetMask.Building)
                score += 0.1f;

            if (threat > 0f)
            {
                score += Mathf.Clamp(
                    counterThreat, 0f, 3f) * 0.7f;

                if (counterThreat <= 0f)
                    score -= 0.6f;
            }

            return Mathf.Max(0f, score);
        }

        private float ScoreSpell(
            CardData card, out Vector2 pos)
        {
            pos = Vector2.zero;

            bool damage =
                card.spellKind == SpellKind.Damage;

            Team me = cards.Team;

            float bestValue = 0f;

            foreach (var center in Damageable.All)
            {
                if (!Eligible(center, damage, me))
                    continue;

                float value = 0f;

                foreach (var other in Damageable.All)
                {
                    if (!Eligible(other, damage, me))
                        continue;

                    if (Vector2.Distance(
                        center.Position, other.Position)
                        > card.radius)
                        continue;

                    value += damage
                        ? 1f
                        : Mathf.Clamp01(
                            1f - other.CurrentHP / other.MaxHP);
                }

                if (value > bestValue)
                {
                    bestValue = value;
                    pos = center.Position;
                }
            }

            if (damage)
            {
                return bestValue >= 3f
                    ? 1f + bestValue * 0.6f
                    : 0f;
            }

            return bestValue >= 1.2f
                ? 0.8f + bestValue
                : 0f;
        }

        private static bool Eligible(
            Damageable d,
            bool damageSpell,
            Team me)
        {
            return d != null &&
                   !d.IsDead &&
                   d.MaxHP > 0f &&
                   d.Layer != UnitLayer.Building &&
                   (d.Team != me) == damageSpell;
        }

        private Lane ChooseLane()
        {
            if (Random.value > tacticalChance)
            {
                return Random.value < 0.5f
                    ? Lane.Left
                    : Lane.Right;
            }

            float left = LaneThreat(Lane.Left);
            float right = LaneThreat(Lane.Right);

            if (!Mathf.Approximately(left, right))
            {
                return left > right
                    ? Lane.Left
                    : Lane.Right;
            }

            float hpLeft = PlayerTowerHP(Lane.Left);
            float hpRight = PlayerTowerHP(Lane.Right);

            if (!Mathf.Approximately(hpLeft, hpRight))
            {
                return hpLeft < hpRight
                    ? Lane.Left
                    : Lane.Right;
            }

            return Random.value < 0.5f
                ? Lane.Left
                : Lane.Right;
        }

        private float LaneThreat(
            Lane lane,
            bool ownHalfOnly = false,
            TargetMask? mask = null)
        {
            float threat = 0f;

            foreach (var d in Damageable.All)
            {
                if (d == null ||
                    d.IsDead ||
                    d.Team != Team.Player ||
                    d.Layer == UnitLayer.Building)
                    continue;

                if (ownHalfOnly && d.Position.y <= 0f)
                    continue;

                if (mask.HasValue &&
                    !mask.Value.Allows(d.Layer))
                    continue;

                Lane unitLane = d.Position.x < 0f
                    ? Lane.Left
                    : Lane.Right;

                if (unitLane != lane)
                    continue;

                float proximity = Mathf.InverseLerp(
                    -10f, 8.5f, d.Position.y);

                threat += Mathf.Lerp(
                    0.25f, 2.5f, proximity);
            }

            return threat;
        }

        private float PlayerTowerHP(Lane lane)
        {
            var tower = ArenaLayout.Instance.GetTower(
                Team.Player, lane);

            return tower == null ||
                   tower.Health == null ||
                   tower.Health.IsDead
                ? 0f
                : tower.Health.CurrentHP;
        }
    }
}