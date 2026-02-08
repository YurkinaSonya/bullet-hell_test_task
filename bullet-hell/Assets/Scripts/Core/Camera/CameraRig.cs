using Game.Core;
using Game.Core.Events;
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
        private IEventAggregator _eventAggregator;
        private UnityEngine.Camera _camera;
        private bool _cameraChecked;
        private bool _hasLast;
        private Vector3 _lastPosition;
        private Quaternion _lastRotation;

        [Inject]
        private void Construct(ICameraTargetProvider targetProvider, IEventAggregator eventAggregator)
        {
            _targetProvider = targetProvider;
            _eventAggregator = eventAggregator;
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

            PublishCameraMoved();
        }

        private void PublishCameraMoved()
        {
            if (_eventAggregator == null)
                return;

            if (!_cameraChecked)
            {
                _camera = GetComponent<UnityEngine.Camera>();
                _cameraChecked = true;
            }

            var position = transform.position;
            var rotation = transform.rotation;
            var moved = !_hasLast
                || (position - _lastPosition).sqrMagnitude > 0.0001f
                || Quaternion.Angle(rotation, _lastRotation) > 0.05f;

            if (!moved)
                return;

            _eventAggregator.Publish(new EventsProvider.CameraMovedEvent(_camera, position, rotation));
            _lastPosition = position;
            _lastRotation = rotation;
            _hasLast = true;
        }
    }
}
