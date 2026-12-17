using System;

namespace ArcaneTowers
{
    public enum Team { Player, AI }
    public enum Lane { Left, Right }

    /// <summary>Шар цілі: від нього залежить, хто може її атакувати.</summary>
    public enum UnitLayer { Ground, Air, Building }

    /// <summary>Які шари юніт/башта має право атакувати.</summary>
    [Flags]
    public enum TargetMask { None = 0, Ground = 1, Air = 2, Building = 4 }

    public enum MatchState { Countdown, Playing, Finished }
    public enum MatchResult { Victory, Defeat, Draw }   // з погляду гравця

    public enum CardType { Unit, Spell }
    public enum SpellKind { Damage, Heal }

    public static class GameExtensions
    {
        public static Team Opposite(this Team t) => t == Team.Player ? Team.AI : Team.Player;

        /// <summary>Напрямок руху по осі Y: гравець іде вгору (+1), ШІ — вниз (-1).</summary>
        public static float Forward(this Team t) => t == Team.Player ? 1f : -1f;

        public static bool Allows(this TargetMask mask, UnitLayer layer)
            => (mask & (TargetMask)(1 << (int)layer)) != 0;
    }
}
