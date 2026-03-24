using UnityEngine;

namespace StrikeFront.Ads
{
    /// <summary>
    /// Logs interstitial calls. Replace with Unity LevelPlay / AdMob / etc.
    /// </summary>
    public class StubInterstitialAds : MonoBehaviour, IAdsProvider
    {
        public void TryShowInterstitial()
        {
            Debug.Log("[Strike Front][Ads] Interstitial requested (stub).");
        }
    }
}
