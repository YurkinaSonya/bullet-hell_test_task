using Game.Services.Camera;
using UnityEngine;
using Zenject;

namespace Game.Core.Camera
{
    /// <summary>
    /// Camera rig that follows a target on the XZ plane with fixed pitch.
    /// </summary>
    public sealed class CameraRig : MonoBehaviour, ILateTickable
    {
        [Header("Follow")]
        [SerializeField] private Vector3 _targetOffset = Vector3.zero;
        [SerializeField] private float _distance = 12f;
        [SerializeField] private float _smoothTime = 0.15f;

        [Header("Rotation")]
        [SerializeField] private float _pitch = 60f;
        [SerializeField] private float _yaw = 0f;

        private Vector3 _velocity;
        private ICameraTargetProvider _targetProvider;

        [Inject]
        private void Construct(ICameraTargetProvider targetProvider)
        {
            _targetProvider = targetProvider;
        }

        public void LateTick()
        {
            if (_targetProvider == null || _targetProvider.Target == null) return;

            var targetPosition = _targetProvider.Target.position + _targetOffset;
            var rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            var desiredPosition = targetPosition + rotation * (Vector3.back * _distance);

            if (_smoothTime <= 0f)
            {
                transform.position = desiredPosition;
            }
            else
            {
                transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref _velocity, _smoothTime);
            }

            transform.rotation = rotation;
        }
    }
}
