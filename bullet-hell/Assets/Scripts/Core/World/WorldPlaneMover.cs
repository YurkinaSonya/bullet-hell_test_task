using Game.Services.World;
using UnityEngine;
using Zenject;

namespace Game.Core.World
{
    /// <summary>
    /// Simple plane movement component that clamps to world bounds.
    /// </summary>
    public sealed class WorldPlaneMover : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _planeY = 0f;

        private IWorldBounds _worldBounds;

        [Inject]
        private void Construct(IWorldBounds worldBounds)
        {
            _worldBounds = worldBounds;
        }

        private void Update()
        {
            var inputX = Input.GetAxisRaw("Horizontal");
            var inputZ = Input.GetAxisRaw("Vertical");

            if (Mathf.Abs(inputX) < 0.0001f && Mathf.Abs(inputZ) < 0.0001f)
                return;

            var position = transform.position;
            position.x += inputX * _moveSpeed * Time.deltaTime;
            position.z += inputZ * _moveSpeed * Time.deltaTime;
            position.y = _planeY;

            if (_worldBounds != null)
                position = _worldBounds.ClampPosition(position);

            transform.position = position;
        }
    }
}
