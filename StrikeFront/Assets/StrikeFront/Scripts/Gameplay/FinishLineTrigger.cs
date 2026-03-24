using StrikeFront.Core;
using UnityEngine;
using UnityEngine.Events;

namespace StrikeFront.Gameplay
{
    public class FinishLineTrigger : MonoBehaviour
    {
        [SerializeField] private UnityEvent onFinished;

        private void Reset()
        {
            var c = GetComponent<Collider>();
            if (c != null)
                c.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            var squad = other.GetComponentInParent<SquadRuntime>();
            if (squad == null)
                return;

            if (squad.Count <= 0)
                return;

            onFinished?.Invoke();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            var c = GetComponent<Collider>();
            if (c != null)
                c.isTrigger = true;
        }
#endif
    }
}
