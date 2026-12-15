namespace ProjectDoll
{
    public readonly struct GridCell
    {
        public readonly int X, Y;
        public GridCell(int x, int y) { X = x; Y = y; }
        public int Distance(GridCell other) =>
            System.Math.Abs(X - other.X) + System.Math.Abs(Y - other.Y);
    }
}
