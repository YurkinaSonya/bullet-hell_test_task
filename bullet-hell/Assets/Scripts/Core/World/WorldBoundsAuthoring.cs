using Game.Domain.World;
using UnityEngine;

namespace Game.Core.World
{
    /// <summary>
    /// Scene authoring for XZ world bounds.
    /// </summary>
    public sealed class WorldBoundsAuthoring : MonoBehaviour
    {
        [SerializeField] private Vector2 _centerXZ = Vector2.zero;
        [SerializeField] private Vector2 _sizeXZ = new Vector2(20f, 20f);

        public WorldBoundsData CreateData()
        {
            return WorldBoundsData.FromCenterSize(_centerXZ.x, _centerXZ.y, _sizeXZ.x, _sizeXZ.y);
        }

        public Vector2 CenterXZ => _centerXZ;
        public Vector2 SizeXZ => _sizeXZ;

        private void OnValidate()
        {
            _sizeXZ.x = Mathf.Max(0f, _sizeXZ.x);
            _sizeXZ.y = Mathf.Max(0f, _sizeXZ.y);
        }
    }
}
