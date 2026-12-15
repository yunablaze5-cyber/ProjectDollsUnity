using System.Collections.Generic;

namespace ProjectDoll
{
    public sealed class SandboxBoard
    {
        public const int Size = 10;
        readonly HashSet<GridCell> walls = new HashSet<GridCell>
        {
            new GridCell(2,2), new GridCell(3,2), new GridCell(6,3),
            new GridCell(6,4), new GridCell(3,5), new GridCell(3,6),
            new GridCell(6,7), new GridCell(7,7)
        };

        public bool Walkable(GridCell cell) =>
            cell.X >= 0 && cell.Y >= 0 && cell.X < Size && cell.Y < Size && !walls.Contains(cell);

        public IEnumerable<GridCell> Neighbors(GridCell cell)
        {
            yield return new GridCell(cell.X + 1, cell.Y);
            yield return new GridCell(cell.X - 1, cell.Y);
            yield return new GridCell(cell.X, cell.Y + 1);
            yield return new GridCell(cell.X, cell.Y - 1);
        }
    }
}
