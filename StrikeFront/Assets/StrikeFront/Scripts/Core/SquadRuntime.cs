using System;
using UnityEngine;

namespace StrikeFront.Core
{
    /// <summary>
    /// Authoritative squad count. Lose when this hits 0 (after gates).
    /// </summary>
    public class SquadRuntime : MonoBehaviour
    {
        [SerializeField] private int startingCount = 5;
        [SerializeField] private int minCount;

        public int Count { get; private set; }

        public event Action<int> OnCountChanged;
        public event Action OnEliminated;

        private void Awake()
        {
            Count = Mathf.Max(minCount, startingCount);
            OnCountChanged?.Invoke(Count);
        }

        public void ResetSquad(int count)
        {
            Count = Mathf.Max(minCount, count);
            OnCountChanged?.Invoke(Count);
        }

        public void ApplyEffect(GateEffect effect)
        {
            var next = SquadMath.Apply(Count, effect);
            Count = Mathf.Max(minCount, next);
            OnCountChanged?.Invoke(Count);

            if (Count <= minCount)
                OnEliminated?.Invoke();
        }
    }
}
