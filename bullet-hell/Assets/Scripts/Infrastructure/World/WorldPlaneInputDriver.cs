using Game.Services.World;
using UnityEngine;

namespace Game.Infrastructure.World
{
    /// <summary>
    /// Optional input driver for plane movement (demo only).
    /// </summary>
    public sealed class WorldPlaneInputDriver : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private MonoBehaviour _moverSource;

        private IWorldPlaneMover _mover;

        private void Awake()
        {
            _mover = _moverSource as IWorldPlaneMover;
            if (_mover == null)
                _mover = GetComponent<IWorldPlaneMover>();
        }

        private void Update()
        {
            if (_mover == null)
                return;

            var inputX = Input.GetAxisRaw("Horizontal");
            var inputZ = Input.GetAxisRaw("Vertical");

            if (Mathf.Abs(inputX) < 0.0001f && Mathf.Abs(inputZ) < 0.0001f)
                return;

            var delta = new Vector3(inputX, 0f, inputZ) * (_moveSpeed * Time.deltaTime);
            _mover.Move(delta);
        }
    }
}
