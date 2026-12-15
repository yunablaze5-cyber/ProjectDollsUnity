using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace ProjectDoll
{
    public sealed class GridSelection : MonoBehaviour
    {
        [SerializeField] Camera view;
        [SerializeField] GridManager manager;
        [SerializeField] Tilemap highlight;
        [SerializeField] TileBase selection;
        public GridCell Selected { get; private set; }
        public bool Ready => view && manager && highlight && selection;

        public void Configure(Camera camera, GridManager board, Tilemap overlay, TileBase marker)
        {
            view = camera;
            manager = board;
            highlight = overlay;
            selection = marker;
        }

        void Awake()
        {
            if (Ready) return;
            Debug.LogError("GridSelection requires a Camera, GridManager, Highlight tilemap and selection tile.", this);
            enabled = false;
        }

        void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null) return;
            if (mouse.rightButton.wasPressedThisFrame) ClearSelection();
            else if (mouse.leftButton.wasPressedThisFrame) SelectRay(view.ScreenPointToRay(mouse.position.ReadValue()));
        }

        public void SelectRay(Ray ray)
        {
            var plane = new Plane(Vector3.forward, manager.GetWorldPosition(Vector2Int.zero));
            if (!plane.Raycast(ray, out float distance)) return;
            var position = manager.GetGridPosition(ray.GetPoint(distance));
            var cell = manager.GetCell(position);
            if (cell == null) return;
            ClearSelection();
            Selected = cell;
            highlight.SetTile((Vector3Int)position, selection);
            Debug.Log($"Selected: ({position.x}, {position.y}) | Walkable: {cell.IsWalkable} | Cost: {cell.MovementCost}", this);
        }

        public void ClearSelection()
        {
            if (Selected != null && highlight) highlight.SetTile((Vector3Int)Selected.Position, null);
            Selected = null;
        }

        void OnDisable() => ClearSelection();
    }
}
