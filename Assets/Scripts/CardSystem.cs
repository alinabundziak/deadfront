using System;
using UnityEngine;

namespace ArcaneTowers
{
    public enum RejectReason
    {
        NotPlaying,
        NotEnoughEnergy,
        InvalidPosition
    }

    public class CardSystem : MonoBehaviour
    {
        [SerializeField] private Team team;
        [SerializeField] private DeckManager deck;
        [SerializeField] private EnergySystem energy;

        public Team Team => team;
        public DeckManager Deck => deck;
        public EnergySystem Energy => energy;

        public event Action<CardData> CardPlayed;

        public event Action<int, RejectReason> CardRejected;

        public bool TryPlayCard(
            int handIndex, Vector2 worldPos)
        {
            if (GameManager.Instance == null ||
                GameManager.Instance.State != MatchState.Playing ||
                Time.timeScale == 0f)
            {
                return Reject(
                    handIndex,
                    RejectReason.NotPlaying);
            }

            CardData card = deck.GetHandCard(handIndex);

            if (card == null)
                return false;

            if (!energy.CanAfford(card.cost))
            {
                return Reject(
                    handIndex,
                    RejectReason.NotEnoughEnergy);
            }

            var arena = ArenaLayout.Instance;

            if (arena == null ||
                !arena.IsInsideArena(worldPos))
            {
                return Reject(
                    handIndex,
                    RejectReason.InvalidPosition);
            }

            if (card.type == CardType.Unit)
            {
                if (card.unit == null)
                    return false;

                if (!arena.TryFindSpawnPosition(
                    team,
                    worldPos,
                    card.unit,
                    out Vector2 pos,
                    out Lane lane))
                {
                    return Reject(
                        handIndex,
                        RejectReason.InvalidPosition);
                }

                if (!energy.TrySpend(card.cost))
                {
                    return Reject(
                        handIndex,
                        RejectReason.NotEnoughEnergy);
                }

                MatchStatistics.RecordCard(team, card);
                UnitSpawner.Spawn(
                    card.unit,
                    team,
                    lane,
                    pos);

                AudioManager.Play(
                    "UnitDeploy", 0.5f);
            }
            else
            {
                if (card.spellPrefab == null)
                    return false;

                if (!energy.TrySpend(card.cost))
                {
                    return Reject(
                        handIndex,
                        RejectReason.NotEnoughEnergy);
                }

                MatchStatistics.RecordCard(team, card);
                var fx = Instantiate(
                    card.spellPrefab,
                    arena.ClampToArena(worldPos),
                    Quaternion.identity);

                fx.Init(card, team);

                AudioManager.Play(
                    card.spellKind == SpellKind.Damage
                        ? "Fireball"
                        : "Heal");
            }

            deck.UseCard(handIndex);

            CardPlayed?.Invoke(card);

            return true;
        }

        private bool Reject(
            int index,
            RejectReason reason)
        {
            if (team == Team.Player &&
                reason != RejectReason.NotPlaying)
            {
                AudioManager.Play(
                    "InvalidAction", 0.6f);
            }

            CardRejected?.Invoke(index, reason);

            return false;
        }
    }
}