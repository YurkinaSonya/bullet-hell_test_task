using UnityEngine;

namespace Game.Infrastructure.World
{
    /// <summary>
    /// Tile view wrapper that supports sizing, materials and visibility.
    /// </summary>
    public sealed class WorldTileView : MonoBehaviour
    {
        [SerializeField] private Transform _visualRoot;
        [SerializeField] private TileOrientation _orientation = TileOrientation.XZ;

        private Renderer[] _renderers;

        public void Initialize(Vector2 size, Material material)
        {
            if (_visualRoot == null)
                _visualRoot = transform;

            ApplySize(size);
            CacheRenderers();

            if (material != null)
                ApplyMaterial(material);
        }

        public void SetVisible(bool visible)
        {
            if (_renderers == null || _renderers.Length == 0)
                CacheRenderers();

            for (var i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null)
                    _renderers[i].enabled = visible;
            }
        }

        public Bounds GetWorldBounds()
        {
            if (_renderers == null || _renderers.Length == 0)
                CacheRenderers();

            if (_renderers == null || _renderers.Length == 0)
                return new Bounds(transform.position, Vector3.zero);

            var bounds = _renderers[0].bounds;
            for (var i = 1; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null)
                    bounds.Encapsulate(_renderers[i].bounds);
            }

            return bounds;
        }

        private void CacheRenderers()
        {
            _renderers = GetComponentsInChildren<Renderer>(true);
        }

        private void ApplyMaterial(Material material)
        {
            if (_renderers == null || _renderers.Length == 0)
                CacheRenderers();

            for (var i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null)
                    _renderers[i].sharedMaterial = material;
            }
        }

        private void ApplySize(Vector2 size)
        {
            var scale = _visualRoot.localScale;

            switch (_orientation)
            {
                case TileOrientation.XY:
                    scale.x = size.x;
                    scale.y = size.y;
                    break;
                default:
                    scale.x = size.x;
                    scale.z = size.y;
                    break;
            }

            _visualRoot.localScale = scale;
        }

        private enum TileOrientation
        {
            XZ,
            XY
        }
    }
}
