using System.Collections.Generic;

namespace ProjectDoll
{
    // Uniform movement cost. The predecessor map doubles as a range lookup.
    public sealed class Pathfinding
    {
        readonly Dictionary<GridCell, GridCell> previous = new Dictionary<GridCell, GridCell>();
        public Pathfinding(SandboxBoard map, GridCell start, GridCell occupied, int limit)
        {
            var queue = new Queue<GridCell>();
            previous.Add(start, start);
            queue.Enqueue(start);
            for (int depth = 0; depth < limit && queue.Count > 0; depth++)
            {
                int count = queue.Count;
                while (count-- > 0)
                {
                    var cell = queue.Dequeue();
                    foreach (var next in map.Neighbors(cell))
                    {
                        if (!map.Walkable(next) || occupied.Equals(next) || previous.ContainsKey(next)) continue;
                        previous.Add(next, cell);
                        queue.Enqueue(next);
                    }
                }
            }
        }

        public bool Contains(GridCell cell) => previous.ContainsKey(cell);

        public List<GridCell> Route(GridCell end)
        {
            var steps = new List<GridCell>();
            if (!Contains(end)) return steps;
            while (!previous[end].Equals(end))
            {
                steps.Add(end);
                end = previous[end];
            }
            steps.Reverse();
            return steps;
        }
    }
}
