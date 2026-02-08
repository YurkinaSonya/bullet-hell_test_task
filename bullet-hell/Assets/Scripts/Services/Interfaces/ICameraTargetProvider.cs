using UnityEngine;

namespace Game.Services.Camera
{
    /// <summary>
    /// Supplies a target transform for camera follow logic.
    /// </summary>
    public interface ICameraTargetProvider
    {
        Transform Target { get; }
    }
}
