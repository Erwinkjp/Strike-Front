using UnityEngine;

namespace StrikeFront.Gameplay
{
    /// <summary>
    /// Constant forward motion + lateral target from drag input.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class RunnerController : MonoBehaviour
    {
        [SerializeField] private float forwardSpeed = 10f;
        [SerializeField] private float lateralSpeed = 18f;
        [SerializeField] private float lateralMin = -3f;
        [SerializeField] private float lateralMax = 3f;

        private CharacterController _cc;
        private float _targetX;

        public float ForwardSpeed
        {
            get => forwardSpeed;
            set => forwardSpeed = value;
        }

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _targetX = transform.position.x;
        }

        private void Update()
        {
            var p = transform.position;
            var newX = Mathf.MoveTowards(p.x, _targetX, lateralSpeed * Time.deltaTime);
            var deltaZ = forwardSpeed * Time.deltaTime;
            var move = new Vector3(newX - p.x, 0f, deltaZ);
            _cc.Move(move);
        }

        /// <summary>Screen-space drag delta (e.g. from PlayerDragInput), scaled by sensitivity there.</summary>
        public void AddLateralFromDrag(float worldDeltaX)
        {
            _targetX = Mathf.Clamp(_targetX + worldDeltaX, lateralMin, lateralMax);
        }

        public void SetForwardSpeed(float speed)
        {
            forwardSpeed = Mathf.Max(0f, speed);
        }
    }
}
