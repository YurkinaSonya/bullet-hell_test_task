using Game.Domain.World;
using UnityEngine;

namespace Game.Services.World
{
    /// <summary>
    /// Applies world bounds constraints and queries on the XZ plane.
    /// </summary>
    public sealed class WorldBoundsService : IWorldBounds
    {
        private readonly WorldBoundsData _bounds;

        public WorldBoundsService(WorldBoundsData bounds)
        {
            _bounds = bounds;
        }

        public Vector3 ClampPosition(Vector3 position)
        {
            position.x = Mathf.Clamp(position.x, _bounds.MinX, _bounds.MaxX);
            position.z = Mathf.Clamp(position.z, _bounds.MinZ, _bounds.MaxZ);
            return position;
        }

        public bool ContainsXZ(Vector3 position)
        {
            return position.x >= _bounds.MinX && position.x <= _bounds.MaxX
                && position.z >= _bounds.MinZ && position.z <= _bounds.MaxZ;
        }

        public Vector3 ClosestPointXZ(Vector3 position)
        {
            return ClampPosition(position);
        }
    }
}
