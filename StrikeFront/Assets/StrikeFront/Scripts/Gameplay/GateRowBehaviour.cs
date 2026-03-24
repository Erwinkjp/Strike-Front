using StrikeFront.Core;
using UnityEngine;

namespace StrikeFront.Gameplay
{
    /// <summary>
    /// Assign to the gate pair prefab root. References left/right <see cref="GateTrigger"/> children.
    /// </summary>
    public class GateRowBehaviour : MonoBehaviour
    {
        [SerializeField] private GateTrigger leftGate;
        [SerializeField] private GateTrigger rightGate;

        public void Apply(GateEffect left, GateEffect right)
        {
            EnsureTriggers();
            if (leftGate != null)
                leftGate.SetEffect(left);
            if (rightGate != null)
                rightGate.SetEffect(right);
        }

        private void EnsureTriggers()
        {
            if (leftGate != null && rightGate != null)
                return;

            var triggers = GetComponentsInChildren<GateTrigger>(true);
            if (triggers.Length > 0 && leftGate == null)
                leftGate = triggers[0];
            if (triggers.Length > 1 && rightGate == null)
                rightGate = triggers[1];
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            EnsureTriggers();
        }
#endif
    }
}
