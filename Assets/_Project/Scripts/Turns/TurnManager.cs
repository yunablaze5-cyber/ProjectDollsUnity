using System.Collections.Generic;

namespace ProjectDoll
{
    public enum Phase { Player, Enemy, Victory, Defeat }

    public sealed class TurnManager
    {
        public readonly GridManager Grid = new GridManager();
        public readonly Unit Ally = new Unit(new GridCell(1,8), 24, 8, 4);
        public readonly Unit Enemy = new Unit(new GridCell(8,1), 20, 6, 3);
        public Phase State { get; private set; } = Phase.Player;
        public int Round { get; private set; } = 1;
        public bool Moved { get; private set; }
        public Pathfinding Range { get; private set; }
        public bool CanAttack => State == Phase.Player && Ally.Position.Distance(Enemy.Position) == 1;

        public TurnManager() => BeginRound();

        void BeginRound()
        {
            State = Phase.Player;
            Moved = false;
            Range = new Pathfinding(Grid, Ally.Position, Enemy.Position, Ally.Move);
        }

        public bool Move(GridCell target)
        {
            if (State != Phase.Player || Moved || !Range.Contains(target) || target.Equals(Ally.Position))
                return false;
            Ally.Position = target;
            Moved = true;
            return true;
        }

        public void Attack()
        {
            if (!CanAttack) return;
            Enemy.Hit(Ally.Damage);
            State = Enemy.HP == 0 ? Phase.Victory : Phase.Enemy;
        }

        public void EndTurn()
        {
            if (State == Phase.Player) State = Phase.Enemy;
        }

        public void EnemyTurn()
        {
            if (State != Phase.Enemy) return;
            var paths = new Pathfinding(Grid, Enemy.Position, Ally.Position, GridManager.Size * GridManager.Size);
            List<GridCell> best = null;
            foreach (var next in Grid.Neighbors(Ally.Position))
            {
                if (!paths.Contains(next)) continue;
                var route = paths.Route(next);
                if (best == null || route.Count < best.Count) best = route;
            }
            if (best != null && best.Count > 0)
                Enemy.Position = best[System.Math.Min(Enemy.Move, best.Count) - 1];
            if (Enemy.Position.Distance(Ally.Position) == 1) Ally.Hit(Enemy.Damage);
            if (Ally.HP == 0) State = Phase.Defeat;
            else { Round++; BeginRound(); }
        }
    }
}
