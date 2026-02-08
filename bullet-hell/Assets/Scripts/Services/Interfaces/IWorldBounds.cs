using UnityEngine;

namespace Game.Services.World
{
    /// <summary>
    /// Provides spatial bounds queries on the XZ plane.
    /// </summary>
    public interface IWorldBounds
    {
        Vector3 ClampPosition(Vector3 position);
        bool ContainsXZ(Vector3 position);
        Vector3 ClosestPointXZ(Vector3 position);
    }
}
