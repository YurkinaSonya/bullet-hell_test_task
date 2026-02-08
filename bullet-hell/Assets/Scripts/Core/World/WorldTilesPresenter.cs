using Game.Services.Camera;
using Game.Services.World;
using UnityEngine;
using Zenject;

namespace Game.Core.World
{
    /// <summary>
    /// Optional visual tiling system that repositions quads around a target.
    /// </summary>
    public sealed class WorldTilesPresenter : MonoBehaviour, IWorldTilesPresenter
    {
        [SerializeField] private bool _enabled;
        [SerializeField] private int _gridSize = 3;
        [SerializeField] private float _tileSize = 10f;
        [SerializeField] private float _planeY = 0f;
        [SerializeField] private Transform _tileRoot;
        [SerializeField] private GameObject _tilePrefab;
        [SerializeField] private Material _tileMaterial;
        [SerializeField] private Transform _targetOverride;

        private Transform _target;
        private Transform[] _tiles;
        private int _currentTileX;
        private int _currentTileZ;
        private ICameraTargetProvider _targetProvider;

        public bool Enabled => _enabled;

        [InjectOptional]
        private void Construct(ICameraTargetProvider targetProvider)
        {
            _targetProvider = targetProvider;
        }

        private void Awake()
        {
            if (_tileRoot == null)
                _tileRoot = transform;
        }

        private void Start()
        {
            if (!_enabled)
                return;

            _target = ResolveTarget();
            if (_target == null)
                return;

            NormalizeSettings();
            BuildTiles();
            SetCurrentTileFromTarget();
            UpdateTiles();
        }

        private void LateUpdate()
        {
            if (!_enabled)
                return;

            if (_target == null)
            {
                _target = ResolveTarget();
                if (_target == null)
                    return;
            }

            var tileX = Mathf.FloorToInt(_target.position.x / _tileSize);
            var tileZ = Mathf.FloorToInt(_target.position.z / _tileSize);

            if (tileX == _currentTileX && tileZ == _currentTileZ)
                return;

            _currentTileX = tileX;
            _currentTileZ = tileZ;
            UpdateTiles();
        }

        private Transform ResolveTarget()
        {
            if (_targetOverride != null)
                return _targetOverride;

            if (_targetProvider != null && _targetProvider.Target != null)
                return _targetProvider.Target;

            return null;
        }

        private void NormalizeSettings()
        {
            if (_gridSize < 1) _gridSize = 1;
            if ((_gridSize % 2) == 0) _gridSize += 1;
            if (_tileSize < 0.1f) _tileSize = 0.1f;
        }

        private void SetCurrentTileFromTarget()
        {
            _currentTileX = Mathf.FloorToInt(_target.position.x / _tileSize);
            _currentTileZ = Mathf.FloorToInt(_target.position.z / _tileSize);
        }

        private void BuildTiles()
        {
            var total = _gridSize * _gridSize;
            _tiles = new Transform[total];

            for (var i = 0; i < total; i++)
            {
                var tile = CreateTile(i);
                _tiles[i] = tile;
            }
        }

        private Transform CreateTile(int index)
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

                var collider = tileObject.GetComponent<Collider>();
                if (collider != null)
                    collider.enabled = false;
            }

            tileObject.name = $"Tile_{index}";

            var tileTransform = tileObject.transform;
            tileTransform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            tileTransform.localScale = new Vector3(_tileSize, _tileSize, 1f);

            if (_tileMaterial != null)
            {
                var renderer = tileObject.GetComponent<MeshRenderer>();
                if (renderer != null)
                    renderer.sharedMaterial = _tileMaterial;
            }

            return tileTransform;
        }

        private void UpdateTiles()
        {
            if (_tiles == null || _tiles.Length == 0)
                return;

            var half = _gridSize / 2;
            var index = 0;

            for (var z = -half; z <= half; z++)
            {
                for (var x = -half; x <= half; x++)
                {
                    var tile = _tiles[index++];
                    if (tile == null) continue;

                    var worldX = (_currentTileX + x) * _tileSize;
                    var worldZ = (_currentTileZ + z) * _tileSize;
                    tile.position = new Vector3(worldX, _planeY, worldZ);
                }
            }
        }

        private void OnValidate()
        {
            NormalizeSettings();
        }
    }
}
