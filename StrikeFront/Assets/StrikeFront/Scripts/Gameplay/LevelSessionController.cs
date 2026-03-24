using UnityEngine;

namespace StrikeFront.Gameplay
{
    /// <summary>
    /// Picks a level from a <see cref="LevelCatalog"/> and rebuilds the track.
    /// </summary>
    public class LevelSessionController : MonoBehaviour
    {
        [SerializeField] private LevelCatalog catalog;
        [SerializeField] private LevelRunner runner;
        [SerializeField] private Transform playerResetRoot;
        [SerializeField] private GameFlowController flow;

        public int CurrentIndex { get; private set; }

        private void Start()
        {
            if (catalog == null || catalog.levels == null || catalog.levels.Length == 0)
                return;

            StartLevel(0);
        }

        public void StartLevel(int index)
        {
            if (catalog == null || catalog.levels == null || catalog.levels.Length == 0 || runner == null)
                return;

            CurrentIndex = Mathf.Clamp(index, 0, catalog.levels.Length - 1);
            var data = catalog.levels[CurrentIndex];
            if (data == null)
                return;

            runner.SetLevel(data);
            runner.BuildLevel();
            flow?.ResetFlow();

            if (playerResetRoot != null)
            {
                var p = playerResetRoot.position;
                playerResetRoot.position = new Vector3(p.x, p.y, 0f);
            }
        }

        public void AdvanceOrLoop()
        {
            if (catalog == null || catalog.levels == null || catalog.levels.Length == 0)
                return;

            var next = CurrentIndex + 1;
            if (next >= catalog.levels.Length)
                next = 0;

            StartLevel(next);
        }
    }
}
