using System;
using UnityEngine;

namespace ProjectDoll
{
    // Coordinates alone define identity, even when terrain changes.
    [Serializable]
    public sealed class GridCell : IEquatable<GridCell>
    {
        [field: SerializeField] public Vector2Int Position { get; private set; }
        [field: SerializeField] public bool IsWalkable { get; private set; }
        [field: SerializeField] public int MovementCost { get; private set; }

        public GridCell(Vector2Int position, bool walkable, int movementCost = 1)
        {
            if (movementCost < 1) throw new ArgumentOutOfRangeException(nameof(movementCost));
            Position = position;
            IsWalkable = walkable;
            MovementCost = movementCost;
        }

        public GridCell(int x, int y) : this(new Vector2Int(x, y), true) { }
        public int X => Position.x;
        public int Y => Position.y;
        public int Distance(GridCell other) => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
        public bool Equals(GridCell other) => other != null && Position == other.Position;
        public override bool Equals(object obj) => Equals(obj as GridCell);
        public override int GetHashCode() => Position.GetHashCode();
    }
}
