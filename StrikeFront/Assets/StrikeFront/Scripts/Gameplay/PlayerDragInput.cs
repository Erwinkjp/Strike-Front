using UnityEngine;

namespace StrikeFront.Gameplay
{
    /// <summary>
    /// Maps touch/mouse drag to lateral movement on a ground plane at runner height.
    /// </summary>
    public class PlayerDragInput : MonoBehaviour
    {
        [SerializeField] private RunnerController runner;
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] private float sensitivity = 0.02f;
        [SerializeField] private LayerMask groundMask = ~0;

        private Vector3 _lastGround;

        private void Awake()
        {
            if (gameplayCamera == null)
                gameplayCamera = Camera.main;
        }

        private void Update()
        {
            if (runner == null || gameplayCamera == null)
                return;

            var down = IsPointerDown();
            var pos = PointerPosition();

            if (!TryProjectToGround(pos, out var ground))
                return;

            if (down)
            {
                if (IsPointerPressedThisFrame())
                    _lastGround = ground;
                else
                {
                    var delta = ground - _lastGround;
                    _lastGround = ground;
                    runner.AddLateralFromDrag(delta.x * sensitivity);
                }
            }
        }

        private static bool IsPointerPressedThisFrame()
        {
            if (Input.touchCount > 0)
                return Input.GetTouch(0).phase == TouchPhase.Began;
            return Input.GetMouseButtonDown(0);
        }

        private static bool IsPointerDown()
        {
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                return t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary || t.phase == TouchPhase.Began;
            }

            return Input.GetMouseButton(0);
        }

        private static Vector2 PointerPosition()
        {
            if (Input.touchCount > 0)
                return Input.GetTouch(0).position;
            return Input.mousePosition;
        }

        private bool TryProjectToGround(Vector2 screen, out Vector3 ground)
        {
            var ray = gameplayCamera.ScreenPointToRay(screen);
            var plane = new Plane(Vector3.up, Vector3.zero);
            if (!plane.Raycast(ray, out var enter))
            {
                ground = default;
                return false;
            }

            ground = ray.GetPoint(enter);

            if (groundMask.value != 0)
            {
                if (Physics.Raycast(ray, out var hit, 200f, groundMask))
                    ground = hit.point;
            }

            return true;
        }
    }
}
