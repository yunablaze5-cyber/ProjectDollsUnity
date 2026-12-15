using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace ProjectDoll
{
    public sealed class GridManager : MonoBehaviour
    {
        [SerializeField, Min(1)] int width = 10;
        [SerializeField, Min(1)] int height = 10;
        [SerializeField] Grid grid;
        [SerializeField] Tilemap ground;
        [SerializeField] Tilemap obstacles;
        readonly Dictionary<Vector2Int, GridCell> cells = new Dictionary<Vector2Int, GridCell>();
        public int Count => cells.Count;

        public void Configure(Grid layout, Tilemap floor, Tilemap walls)
        {
            grid = layout;
            ground = floor;
            obstacles = walls;
        }

        void Awake() => GenerateGrid();

        public void GenerateGrid()
        {
            cells.Clear();
            if (!grid || !ground || !obstacles || ground == obstacles ||
                ground.layoutGrid != grid || obstacles.layoutGrid != grid || width < 1 || height < 1)
            {
                Debug.LogError("GridManager requires positive dimensions and distinct Ground and Obstacles tilemaps on the assigned Grid.", this);
                return;
            }
            Populate(cells, width, height, p => ground.HasTile((Vector3Int)p),
                p => obstacles.HasTile((Vector3Int)p));
            Debug.Log($"Grid generated: {Count} cells.", this);
        }

        public static void Populate(Dictionary<Vector2Int, GridCell> destination, int columns, int rows,
            Func<Vector2Int, bool> hasGround, Func<Vector2Int, bool> hasObstacle)
        {
            destination.Clear();
            for (int y = 0; y < rows; y++)
            for (int x = 0; x < columns; x++)
            {
                var p = new Vector2Int(x, y);
                destination.Add(p, new GridCell(p, hasGround(p) && !hasObstacle(p)));
            }
        }

        public bool IsInsideGrid(Vector2Int position) =>
            position.x >= 0 && position.y >= 0 && position.x < width && position.y < height;
        public GridCell GetCell(Vector2Int position) => cells.TryGetValue(position, out var cell) ? cell : null;
        public bool IsWalkable(Vector2Int position) => GetCell(position)?.IsWalkable == true;
        public Vector3 GetWorldPosition(Vector2Int position) => grid.GetCellCenterWorld((Vector3Int)position);
        public Vector2Int GetGridPosition(Vector3 worldPosition) => (Vector2Int)grid.WorldToCell(worldPosition);
    }
}
