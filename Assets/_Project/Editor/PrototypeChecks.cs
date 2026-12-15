using System;

namespace ProjectDoll.Editor
{
    public static class PrototypeChecks
    {

        [UnityEditor.MenuItem("Project DOLL/Run Prototype Checks")]
        public static void Run()
        {
            Verify();
            UnityEngine.Debug.Log("Project DOLL: prototype checks passed.");
        }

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
            VerifyScenarios();
        }

        static void VerifyScenarios()
        {
            var game = new TurnManager(Scenario.Movement);
            var origin = game.Ally.Position;
            game.Use(Skill.Pulse);
            Check(game.Energy == 6 && game.State == Phase.Player, "Reject distant pulse");
            Check(game.Move(new GridCell(4,7)), "Preview move");
            game.UndoMove();
            Check(!game.Moved && game.Ally.Position.Equals(origin), "Undo position");
            Check(game.Move(new GridCell(1,7)), "Change destination");
            game.EndTurn();
            game.UndoMove();
            Check(game.Ally.Position.Equals(new GridCell(1,7)), "No undo after commitment");

            game = new TurnManager(Scenario.Skills, true);
            var target = game.Enemy.Position;
            Check(game.Ally.Position.Distance(target) == 4 && game.CanUse(Skill.Pulse), "Pulse boundary");
            Check(!game.CanUse(Skill.Recover), "No healing at full HP");
            game.Use(Skill.Pulse);
            game.Use(Skill.Pulse);
            Check(game.Enemy.HP == 10 && game.Energy == 3, "Single action");
            game.EnemyTurn();
            Check(game.Energy == 4 && game.Enemy.Position.Equals(target), "Stationary and recharge");
            game.Use(Skill.Pulse);
            game.EnemyTurn();
            Check(game.State == Phase.Victory && game.Ally.HP == 24, "Pulse victory");
            Check(!game.CanUse(Skill.Guard), "Terminal skill lock");

            game = new TurnManager(Scenario.Melee, true);
            Check(game.CanAttack, "Melee start");
            game.Use(Skill.Guard);
            game.EnemyTurn();
            Check(game.Ally.HP == 22, "Guard mitigation");
            game.Use(Skill.Recover);
            Check(game.Ally.HP == 24, "Healing cap");
            game.EnemyTurn();
            Check(game.Ally.HP == 18, "Guard expires");
            for (int i=0; i<4; i++)
            {
                game.Use(Skill.Recover);
                game.EnemyTurn();
            }
            Check(game.Energy == 1 && !game.CanUse(Skill.Pulse), "Insufficient energy");
            game.Use(Skill.Recover);
            Check(game.State == Phase.Player && game.Energy == 1, "No invalid cost");
            game.ToggleStationary();
            Check(!game.Stationary, "Toggle AI");
        }
    }
}
