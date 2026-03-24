using StrikeFront.Core;
using UnityEngine;

namespace StrikeFront.Gameplay
{
    [RequireComponent(typeof(Collider))]
    public class GateTrigger : MonoBehaviour
    {
        [SerializeField] private GateEffect effect;
        [SerializeField] private bool oneShot = true;

        private bool _used;

        public GateEffect Effect => effect;

        public void SetEffect(GateEffect e)
        {
            effect = e;
            _used = false;
        }

        private void Reset()
        {
            var c = GetComponent<Collider>();
            c.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (oneShot && _used)
                return;

            var squad = other.GetComponentInParent<SquadRuntime>();
            if (squad == null)
                return;

            squad.ApplyEffect(effect);
            if (oneShot)
                _used = true;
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
