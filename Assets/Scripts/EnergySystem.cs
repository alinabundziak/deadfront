using System;
using UnityEngine;

namespace ArcaneTowers
{
    public class EnergySystem : MonoBehaviour
    {
        [SerializeField] private float maxEnergy = 10f;
        [SerializeField] private float startEnergy = 5f;
        [SerializeField] private float secondsPerUnit = 3f;

        public float Current { get; private set; }
        public float Max => maxEnergy;
        public int Whole => Mathf.FloorToInt(Current);

        public event Action<float> Changed;

        private void Awake()
        {
            Current = Mathf.Clamp(startEnergy, 0f, maxEnergy);
        }

        private void Update()
        {
            var gm = GameManager.Instance;

            if (gm == null ||
                gm.State != MatchState.Playing ||
                Current >= maxEnergy)
                return;

            float rate =
                gm.EnergyRegenMultiplier /
                Mathf.Max(0.01f, secondsPerUnit);

            Current = Mathf.Min(
                maxEnergy,
                Current + rate * Time.deltaTime);

            Changed?.Invoke(Current);
        }

        public bool CanAfford(int cost)
        {
            return cost >= 0 &&
                   Current >= cost - 0.0001f;
        }

        public bool TrySpend(int cost)
        {
            if (!CanAfford(cost))
                return false;

            Current = Mathf.Max(0f, Current - cost);

            Changed?.Invoke(Current);

            return true;
        }
    }
}