using UnityEngine;

namespace Game.Core.Camera
{
    /// <summary>
    /// Rotates a sprite toward the camera around the Y axis only.
    /// </summary>
    public sealed class BillboardToCamera : MonoBehaviour
    {
        [SerializeField] private Transform _cameraTransform;

        private bool _cameraCached;

        private void Awake()
        {
            TryCacheCamera();
        }

        private void LateUpdate()
        {
            if (!_cameraCached)
                TryCacheCamera();

            if (!_cameraCached)
                return;

            var toCamera = _cameraTransform.position - transform.position;
            toCamera.y = 0f;

            if (toCamera.sqrMagnitude <= 0.0001f)
                return;

            transform.rotation = Quaternion.LookRotation(toCamera, Vector3.up);
        }

        private void TryCacheCamera()
        {
            if (_cameraTransform != null)
            {
                _cameraCached = true;
                return;
            }

            var mainCamera = UnityEngine.Camera.main;
            if (mainCamera == null)
                return;

            _cameraTransform = mainCamera.transform;
            _cameraCached = true;
        }
    }
}
