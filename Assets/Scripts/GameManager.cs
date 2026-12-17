using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ArcaneTowers
{
    /// <summary>Стан матчу: відлік, таймер 4 хв, остання хвилина, умови перемоги/поразки.</summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private float matchDuration = 240f;       // 4 хвилини
        [SerializeField] private float lastMinuteThreshold = 60f;
        [SerializeField] private int countdownSeconds = 3;
        [SerializeField] private ArenaLayout arena;

        public MatchState State { get; private set; } = MatchState.Countdown;
        public float TimeLeft { get; private set; }
        public bool IsLastMinute { get; private set; }

        /// <summary>Множник регенерації енергії: ×2 в останню хвилину.</summary>
        public float EnergyRegenMultiplier => IsLastMinute ? 2f : 1f;

        public event Action<int> CountdownTick;                    // 3, 2, 1, 0 (= "БІЙ!")
        public event Action<float> TimerChanged;
        public event Action LastMinuteStarted;                     // сюди підписуйте музику/UI
        public event Action<MatchResult, string> MatchEnded;      // результат + причина

        // Скільки башт кожної команди ВТРАЧЕНО
        private readonly Dictionary<Team, int> towersLost = new Dictionary<Team, int>
        {
            { Team.Player, 0 }, { Team.AI, 0 }
        };

        private void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;
            TimeLeft = matchDuration;
        }

        private void OnEnable() { Tower.Destroyed += OnTowerDestroyed; }
        private void OnDisable() { Tower.Destroyed -= OnTowerDestroyed; }

        private IEnumerator Start()
        {
            yield return null;

            for (int s = countdownSeconds; s > 0; s--)
            {
                AudioManager.Play("Countdown", 0.8f);

                CountdownTick?.Invoke(s);

                yield return new WaitForSeconds(1f);
            }

            AudioManager.Play("BattleStart");

            CountdownTick?.Invoke(0);

            State = MatchState.Playing;

            TimerChanged?.Invoke(TimeLeft);
        }

        private void Update()
        {
            if (State != MatchState.Playing) return;

            TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
            TimerChanged?.Invoke(TimeLeft);

            if (!IsLastMinute && TimeLeft <= lastMinuteThreshold)
            {
                IsLastMinute = true;                 // EnergySystem одразу почне регенерувати вдвічі швидше
                LastMinuteStarted?.Invoke();
            }

            if (TimeLeft <= 0f) ResolveByTime();
        }

        private void OnTowerDestroyed(Tower tower)
        {
            if (State != MatchState.Playing) return;

            if (tower.IsFortress)   // знищення фортеці — миттєвий кінець матчу
            {
                bool playerWins = tower.Team == Team.AI;
                EndMatch(playerWins ? MatchResult.Victory : MatchResult.Defeat, "Головну фортецю знищено");
                return;
            }
            towersLost[tower.Team]++;
        }

        /// <summary>Час вийшов: 1) більше знищених башт, 2) більше сумарного HP споруд, 3) нічия.</summary>
        private void ResolveByTime()
        {
            int playerScore = towersLost[Team.AI];      // башт ШІ, знищених гравцем
            int aiScore = towersLost[Team.Player];
            if (playerScore != aiScore)
            {
                EndMatch(playerScore > aiScore ? MatchResult.Victory : MatchResult.Defeat,
                         $"Знищено башт: {playerScore} : {aiScore}");
                return;
            }

            float playerHp = arena.TotalStructureHP(Team.Player);
            float aiHp = arena.TotalStructureHP(Team.AI);
            if (Mathf.Abs(playerHp - aiHp) > 0.5f)
            {
                EndMatch(playerHp > aiHp ? MatchResult.Victory : MatchResult.Defeat,
                         $"HP споруд: {playerHp:0} : {aiHp:0}");
                return;
            }
            EndMatch(MatchResult.Draw, "Рівні башти та HP");
        }

        private void EndMatch(MatchResult result, string reason)
        {
            State = MatchState.Finished;

            AudioManager.SetMusicPaused(true);

            if (result == MatchResult.Victory)
            {
                AudioManager.Play("Victory");
            }
            else if (result == MatchResult.Defeat)
            {
                AudioManager.Play("Defeat");
            }

            MatchEnded?.Invoke(result, reason);
        }

        public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
