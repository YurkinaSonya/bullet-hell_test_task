using Game.Core.Feature;
using Game.Services.World;
using UnityEngine;
using Zenject;

namespace Game.Infrastructure.World
{
    /// <summary>
    /// Optional input driver for plane movement (demo only).
    /// </summary>
    public sealed class WorldPlaneInputDriver : MonoBehaviour, IGameFeatureInitializable, ITickable
    {
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private MonoBehaviour _moverSource;

        private IWorldPlaneMover _mover;

        public void Initialize()
        {
            _mover = ResolveMover();
        }

        public void Tick()
        {
            if (_mover == null)
            {
                _mover = ResolveMover();
                if (_mover == null)
                    return;
            }

            if (_mover == null)
                return;

            var inputX = Input.GetAxisRaw("Horizontal");
            var inputZ = Input.GetAxisRaw("Vertical");

            if (Mathf.Abs(inputX) < 0.0001f && Mathf.Abs(inputZ) < 0.0001f)
                return;

            var delta = new Vector3(inputX, 0f, inputZ) * (_moveSpeed * Time.deltaTime);
            _mover.Move(delta);
        }

        private IWorldPlaneMover ResolveMover()
        {
            if (_moverSource is IWorldPlaneMover mover)
                return mover;

            return GetComponent<IWorldPlaneMover>();
        }
    }
}
