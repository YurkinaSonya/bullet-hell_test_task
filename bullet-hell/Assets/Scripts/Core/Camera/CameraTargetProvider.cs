using Game.Services.Camera;
using UnityEngine;

namespace Game.Core.Camera
{
    /// <summary>
    /// Scene-authoring component that exposes a camera follow target.
    /// </summary>
    public sealed class CameraTargetProvider : MonoBehaviour, ICameraTargetProvider
    {
        [SerializeField] private Transform _target;

        public Transform Target => _target != null ? _target : transform;
    }
}
