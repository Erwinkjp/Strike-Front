using StrikeFront.Core;
using UnityEngine;

namespace StrikeFront.Gameplay
{
    /// <summary>
    /// Spawns gate rows from LevelData along +Z and wires labels (optional).
    /// </summary>
    public class LevelRunner : MonoBehaviour
    {
        [SerializeField] private LevelData level;
        [SerializeField] private GameObject gatePairPrefab;
        [SerializeField] private Transform trackRoot;
        [SerializeField] private SquadRuntime squad;
        [SerializeField] private RunnerController runner;

        [Header("Finish")]
        [SerializeField] private GameObject finishPrefab;
        [SerializeField] private float finishPadding = 4f;

        [Tooltip("If off, call BuildLevel manually (e.g. from LevelSessionController).")]
        [SerializeField] private bool buildAutomatically = true;

        public LevelData Level => level;

        public float TrackLength { get; private set; }

        public void SetLevel(LevelData data)
        {
            level = data;
        }

        private void Start()
        {
            if (buildAutomatically)
                BuildLevel();
        }

        /// <summary>Rebuild track (e.g. after changing <see cref="LevelData"/> at runtime).</summary>
        public void BuildLevel()
        {
            ClearSpawned();

            if (level == null || gatePairPrefab == null)
                return;

            TrackLength = Mathf.Max(8f, level.durationSeconds * level.forwardSpeed);
            if (runner != null)
                runner.SetForwardSpeed(level.forwardSpeed);

            var root = trackRoot != null ? trackRoot : transform;

            foreach (var row in level.gates)
            {
                var z = Mathf.Clamp01(row.normalizedDistance) * TrackLength;
                var instance = Instantiate(gatePairPrefab, root);
                RegisterSpawn(instance);
                instance.transform.localPosition = new Vector3(0f, 0f, z);
                instance.transform.localRotation = Quaternion.identity;

                var rowBehaviour = instance.GetComponent<GateRowBehaviour>();
                if (rowBehaviour != null)
                    rowBehaviour.Apply(row.leftGate, row.rightGate);
            }

            if (finishPrefab != null)
            {
                var fin = Instantiate(finishPrefab, root);
                RegisterSpawn(fin);
                fin.transform.localPosition = new Vector3(0f, 0f, TrackLength + finishPadding);
                fin.transform.localRotation = Quaternion.identity;
            }

            if (squad != null)
                squad.ResetSquad(level.startingSquadCount);
        }

        private readonly System.Collections.Generic.List<GameObject> _spawned = new System.Collections.Generic.List<GameObject>();

        private void ClearSpawned()
        {
            foreach (var go in _spawned)
            {
                if (go != null)
                    Destroy(go);
            }

            _spawned.Clear();
        }

        private void RegisterSpawn(GameObject go)
        {
            if (go != null)
                _spawned.Add(go);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (level == null)
                return;

            var len = Mathf.Max(8f, level.durationSeconds * level.forwardSpeed);
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, transform.position + new Vector3(0f, 0f, len));
        }
#endif
    }
}
