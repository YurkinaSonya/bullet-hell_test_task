using System;
using Game.Core;
using Game.Core.Events;
using Game.Core.Feature;
using Game.Domain.World;
using Game.Services.World;
using UnityEngine;
using Zenject;

namespace Game.Infrastructure.World
{
    /// <summary>
    /// Visual tiling system that keeps tiles inside bounds and hides them when off-camera.
    /// </summary>
    public sealed class WorldTilesPresenter : MonoBehaviour, IWorldTilesPresenter, IGameFeatureInitializable, IDisposable
    {
        [SerializeField] private bool _enabled = true;
        [SerializeField] private float _targetTileSize = 10f;
        [SerializeField] private float _planeY = 0f;
        [SerializeField] private Transform _tileRoot;
        [SerializeField] private GameObject _tilePrefab;
        [SerializeField] private Material _tileMaterial;
        [SerializeField] private Camera _cameraOverride;
        [SerializeField] private bool _useCameraCulling = true;
        [SerializeField] private float _cullPadding = 0.5f;

        private WorldBoundsData _bounds;
        private IEventAggregator _eventAggregator;
        private Camera _camera;
        private Plane[] _frustumPlanes;
        private WorldTileView[] _tiles;
        private bool _subscribed;

        public bool Enabled => _enabled;

        [Inject]
        private void Construct(WorldBoundsData bounds, IEventAggregator eventAggregator)
        {
            _bounds = bounds;
            _eventAggregator = eventAggregator;
        }

        public void Initialize()
        {
            if (!_enabled)
                return;

            if (_tileRoot == null)
                _tileRoot = transform;

            _camera = _cameraOverride != null ? _cameraOverride : Camera.main;
            BuildTiles();
            UpdateVisibility();
            Subscribe();
        }

        public void Dispose()
        {
            if (!_subscribed || _eventAggregator == null)
                return;

            _eventAggregator.Unsubscribe<EventsProvider.CameraMovedEvent>(OnCameraMoved);
            _subscribed = false;
        }

        private void Subscribe()
        {
            if (!_useCameraCulling || _eventAggregator == null || _subscribed)
                return;

            _eventAggregator.Subscribe<EventsProvider.CameraMovedEvent>(OnCameraMoved);
            _subscribed = true;
        }

        private void OnCameraMoved(EventsProvider.CameraMovedEvent evt)
        {
            if (!_enabled || !_useCameraCulling)
                return;

            if (evt == null)
                return;

            if (_camera == null)
            {
                _camera = _cameraOverride != null ? _cameraOverride : (evt.CameraComponent != null ? evt.CameraComponent : Camera.main);
            }

            if (_cameraOverride != null && evt.CameraComponent != _cameraOverride)
                return;

            UpdateVisibility();
        }

        private void BuildTiles()
        {
            var sizeX = Mathf.Max(0f, _bounds.MaxX - _bounds.MinX);
            var sizeZ = Mathf.Max(0f, _bounds.MaxZ - _bounds.MinZ);
            var targetSize = Mathf.Max(0.1f, _targetTileSize);

            var tilesX = Mathf.Max(1, Mathf.FloorToInt(sizeX / targetSize));
            var tilesZ = Mathf.Max(1, Mathf.FloorToInt(sizeZ / targetSize));
            var tileSizeX = sizeX / tilesX;
            var tileSizeZ = sizeZ / tilesZ;

            if (tileSizeX <= 0f) tileSizeX = targetSize;
            if (tileSizeZ <= 0f) tileSizeZ = targetSize;

            var startX = _bounds.MinX + tileSizeX * 0.5f;
            var startZ = _bounds.MinZ + tileSizeZ * 0.5f;
            var total = tilesX * tilesZ;
            _tiles = new WorldTileView[total];

            var index = 0;
            for (var z = 0; z < tilesZ; z++)
            {
                for (var x = 0; x < tilesX; x++)
                {
                    var tileView = CreateTile(index);
                    tileView.transform.position = new Vector3(startX + x * tileSizeX, _planeY, startZ + z * tileSizeZ);
                    tileView.Initialize(new Vector2(tileSizeX, tileSizeZ), _tileMaterial);
                    _tiles[index++] = tileView;
                }
            }
        }

        private WorldTileView CreateTile(int index)
        {
            GameObject tileObject;

            if (_tilePrefab != null)
            {
                tileObject = Instantiate(_tilePrefab, _tileRoot);
            }
            else
            {
                tileObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
                tileObject.transform.SetParent(_tileRoot, false);
                tileObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

                var collider = tileObject.GetComponent<Collider>();
                if (collider != null)
                    collider.enabled = false;
            }

            tileObject.name = $"Tile_{index}";

            var tileView = tileObject.GetComponent<WorldTileView>();
            if (tileView == null)
                tileView = tileObject.AddComponent<WorldTileView>();

            return tileView;
        }

        private void UpdateVisibility()
        {
            if (_tiles == null || _tiles.Length == 0)
                return;

            if (!_useCameraCulling)
            {
                SetAllVisible(true);
                return;
            }

            if (_camera == null)
                _camera = _cameraOverride != null ? _cameraOverride : Camera.main;

            if (_camera == null)
                return;

            if (_frustumPlanes == null || _frustumPlanes.Length != 6)
                _frustumPlanes = new Plane[6];

            GeometryUtility.CalculateFrustumPlanes(_camera, _frustumPlanes);

            for (var i = 0; i < _tiles.Length; i++)
            {
                var tile = _tiles[i];
                if (tile == null) continue;

                var bounds = tile.GetWorldBounds();
                if (_cullPadding > 0f)
                    bounds.Expand(_cullPadding * 2f);

                var visible = GeometryUtility.TestPlanesAABB(_frustumPlanes, bounds);
                tile.SetVisible(visible);
            }
        }

        private void SetAllVisible(bool visible)
        {
            for (var i = 0; i < _tiles.Length; i++)
            {
                var tile = _tiles[i];
                if (tile == null) continue;
                tile.SetVisible(visible);
            }
        }

        private void OnValidate()
        {
            if (_targetTileSize < 0.1f)
                _targetTileSize = 0.1f;

            if (_cullPadding < 0f)
                _cullPadding = 0f;
        }
    }
}
