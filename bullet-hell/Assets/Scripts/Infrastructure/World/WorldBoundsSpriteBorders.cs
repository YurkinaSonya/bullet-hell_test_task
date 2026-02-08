using Game.Core.Feature;
using Game.Domain.World;
using UnityEngine;
using Zenject;

namespace Game.Infrastructure.World
{
    /// <summary>
    /// Positions boundary visuals (sprites or any transforms) along world bounds.
    /// </summary>
    public sealed class WorldBoundsSpriteBorders : MonoBehaviour, IGameFeatureInitializable
    {
        [SerializeField] private Transform _north;
        [SerializeField] private Transform _south;
        [SerializeField] private Transform _east;
        [SerializeField] private Transform _west;
        [SerializeField] private float _planeY = 0f;
        [SerializeField] private float _padding = 0f;

        private WorldBoundsData _bounds;

        [Inject]
        private void Construct(WorldBoundsData bounds)
        {
            _bounds = bounds;
        }

        public void Initialize()
        {
            ApplyBounds();
        }

        private void ApplyBounds()
        {
            var minX = _bounds.MinX - _padding;
            var maxX = _bounds.MaxX + _padding;
            var minZ = _bounds.MinZ - _padding;
            var maxZ = _bounds.MaxZ + _padding;

            var centerX = (minX + maxX) * 0.5f;
            var centerZ = (minZ + maxZ) * 0.5f;
            var sizeX = maxX - minX;
            var sizeZ = maxZ - minZ;

            PositionEdge(_north, new Vector3(centerX, _planeY, maxZ), Axis.X, sizeX);
            PositionEdge(_south, new Vector3(centerX, _planeY, minZ), Axis.X, sizeX);
            PositionEdge(_east, new Vector3(maxX, _planeY, centerZ), Axis.Z, sizeZ);
            PositionEdge(_west, new Vector3(minX, _planeY, centerZ), Axis.Z, sizeZ);
        }

        private static void PositionEdge(Transform edge, Vector3 position, Axis scaleAxis, float length)
        {
            if (edge == null)
                return;

            edge.position = position;

            var scale = edge.localScale;
            switch (scaleAxis)
            {
                case Axis.Z:
                    scale.z = length;
                    break;
                default:
                    scale.x = length;
                    break;
            }

            edge.localScale = scale;
        }

        private enum Axis
        {
            X,
            Z
        }
    }
}
