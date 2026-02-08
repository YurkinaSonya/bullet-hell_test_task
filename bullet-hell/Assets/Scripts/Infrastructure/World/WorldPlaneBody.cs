using Game.Services.World;
using UnityEngine;
using Zenject;

namespace Game.Infrastructure.World
{
    /// <summary>
    /// Plane movement adaptor that clamps to world bounds and keeps a fixed Y.
    /// </summary>
    public sealed class WorldPlaneBody : MonoBehaviour, IWorldPlaneMover
    {
        [SerializeField] private float _planeY = 0f;

        private IWorldBounds _worldBounds;

        public Vector3 Position => transform.position;
        public float PlaneY => _planeY;

        [Inject]
        private void Construct(IWorldBounds worldBounds)
        {
            _worldBounds = worldBounds;
        }

        public void Move(Vector3 worldDelta)
        {
            var position = transform.position;
            position.x += worldDelta.x;
            position.z += worldDelta.z;
            position.y = _planeY;

            if (_worldBounds != null)
                position = _worldBounds.ClampPosition(position);

            transform.position = position;
        }

        public void SetPosition(Vector3 worldPosition)
        {
            worldPosition.y = _planeY;

            if (_worldBounds != null)
                worldPosition = _worldBounds.ClampPosition(worldPosition);

            transform.position = worldPosition;
        }

        private void OnValidate()
        {
            if (float.IsNaN(_planeY) || float.IsInfinity(_planeY))
                _planeY = 0f;
        }
    }
}
