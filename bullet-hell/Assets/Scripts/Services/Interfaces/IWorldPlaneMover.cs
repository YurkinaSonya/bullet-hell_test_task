using UnityEngine;

namespace Game.Services.World
{
    /// <summary>
    /// Abstraction for moving an object on the XZ plane.
    /// </summary>
    public interface IWorldPlaneMover
    {
        Vector3 Position { get; }
        float PlaneY { get; }
        void Move(Vector3 worldDelta);
        void SetPosition(Vector3 worldPosition);
    }
}
