using System;

namespace ProjectDoll.Editor
{
    public static class PrototypeChecks
    {
#if UNITY_EDITOR
        [UnityEditor.MenuItem("Project DOLL/Run Prototype Checks")]
        public static void Run()
        {
            Verify();
            UnityEngine.Debug.Log("Project DOLL: prototype checks passed.");
        }
#endif
        static void Check(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }

        public static void Verify()
        {
            var game = new TurnManager();
            var start = game.Ally.Position;
            Check(!game.Move(new GridCell(-1,8)), "Bounds");
            Check(!game.Move(new GridCell(1,3)), "Movement limit");
            Check(!game.Move(new GridCell(3,6)), "Wall");
            var route = game.Range.Route(new GridCell(4,7));
            Check(route.Count == 4, "Shortest path");
            foreach (var step in route)
            {
                Check(game.Grid.Walkable(step) && start.Distance(step) == 1, "Route continuity");
                start = step;
            }
            game.Attack();
            Check(game.State == Phase.Player && game.Enemy.HP == game.Enemy.MaxHP, "Attack distance");
            Check(game.Move(start) && !game.Move(new GridCell(3,7)), "One move per turn");
            game.EndTurn();
            Check(!game.Move(new GridCell(4,8)), "Enemy phase");
            game.EnemyTurn();
            Check(game.Round == 2 && !game.Moved, "Round reset");
            for (int i = 0; i < 15 && game.State == Phase.Player; i++)
            {
                Check(!game.Range.Contains(game.Enemy.Position), "Occupied cell");
                if (game.CanAttack) game.Attack();
                else game.EndTurn();
                game.EnemyTurn();
            }
            Check(game.State == Phase.Victory && game.Enemy.HP == 0, "Victory");
            game = new TurnManager();
            for (int i = 0; i < 15 && game.State == Phase.Player; i++)
            {
                game.EndTurn();
                game.EnemyTurn();
                Check(game.Grid.Walkable(game.Enemy.Position) &&
                      !game.Ally.Position.Equals(game.Enemy.Position), "Enemy position");
            }
            Check(game.State == Phase.Defeat && game.Ally.HP == 0, "Defeat");
            game.EndTurn();
            game.Attack();
            Check(game.State == Phase.Defeat, "Terminal state");
        }
    }
}
