using StrikeFront.Ads;
using StrikeFront.Core;
using UnityEngine;
using UnityEngine.Events;

namespace StrikeFront.Gameplay
{
    /// <summary>
    /// Wires squad elimination and finish line to UI + interstitial hook.
    /// </summary>
    public class GameFlowController : MonoBehaviour
    {
        [SerializeField] private SquadRuntime squad;
        [SerializeField] private MonoBehaviour adsProviderBehaviour;
        [SerializeField] private bool showInterstitialOnWin = true;
        [SerializeField] private bool showInterstitialOnLose = true;

        [Header("Events")]
        public UnityEvent onLevelWon;
        public UnityEvent onLevelLost;

        private IAdsProvider _ads;
        private bool _ended;

        private void Awake()
        {
            if (adsProviderBehaviour is IAdsProvider p)
                _ads = p;
        }

        private void OnEnable()
        {
            _ended = false;
            if (squad != null)
                squad.OnEliminated += HandleEliminated;
        }

        private void OnDisable()
        {
            if (squad != null)
                squad.OnEliminated -= HandleEliminated;
        }

        public void HandleLevelFinishedSuccess()
        {
            if (_ended)
                return;

            _ended = true;
            onLevelWon?.Invoke();

            if (showInterstitialOnWin)
                _ads?.TryShowInterstitial();
        }

        private void HandleEliminated()
        {
            if (_ended)
                return;

            _ended = true;
            onLevelLost?.Invoke();

            if (showInterstitialOnLose)
                _ads?.TryShowInterstitial();
        }

        public void ResetFlow()
        {
            _ended = false;
        }
    }
}
