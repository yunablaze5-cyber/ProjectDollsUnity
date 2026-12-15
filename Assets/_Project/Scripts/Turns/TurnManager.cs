using System.Collections.Generic;

namespace ProjectDoll
{
    public enum Phase { Player, Enemy, Victory, Defeat }
    public enum Scenario { Movement, Melee, Skills }

    public sealed class TurnManager
    {
        public readonly SandboxBoard Grid = new SandboxBoard();
        public readonly Unit Ally, Enemy;
        public Phase State { get; private set; } = Phase.Player;
        public int Round { get; private set; } = 1;
        public bool Moved { get; private set; }
        public Pathfinding Range { get; private set; }
        public bool CanAttack => State == Phase.Player && Ally.Position.Distance(Enemy.Position) == 1;
        public int Energy { get; private set; } = SkillRules.MaxEnergy;
        public bool Stationary { get; private set; }
        public string Result { get; private set; } = "Elimina al enemigo.";
        GridCell origin;
        bool guarding;

        public TurnManager(Scenario scenario = Scenario.Movement, bool stationary = false)
        {
            Stationary = stationary;
            var start = scenario == Scenario.Movement ? new GridCell(1,8) : new GridCell(4,5);
            var target = scenario == Scenario.Movement ? new GridCell(8,1) :
                         scenario == Scenario.Melee ? new GridCell(5,5) : new GridCell(4,1);
            Ally = new Unit(start, 24, 8, 4);
            Enemy = new Unit(target, 20, 6, 3);
            BeginRound();
        }

        void BeginRound()
        {
            State = Phase.Player;
            Moved = false;
            guarding = false;
            origin = Ally.Position;
            Range = new Pathfinding(Grid, origin, Enemy.Position, Ally.Move);
        }

        public void ToggleStationary()
        {
            if (State == Phase.Player) Stationary = !Stationary;
        }

        public bool Move(GridCell target)
        {
            if (State != Phase.Player || Moved || !Range.Contains(target) || target.Equals(Ally.Position))
                return false;
            Ally.Position = target;
            Moved = true;
            return true;
        }

        public void UndoMove()
        {
            if (State != Phase.Player || !Moved) return;
            Ally.Position = origin;
            Moved = false;
        }

        public void Attack()
        {
            if (CanAttack) Strike("Ataque", Ally.Damage);
        }

        void Strike(string name, int damage)
        {
            int before = Enemy.HP;
            Enemy.Hit(damage);
            Result = name + " -" + (before - Enemy.HP) + " HP";
            State = Enemy.HP == 0 ? Phase.Victory : Phase.Enemy;
        }

        // Pulse ignores obstacles. Its range is measured in orthogonal steps.
        public bool InPulseRange(GridCell target) =>
            Grid.Walkable(target) && !target.Equals(Ally.Position) &&
            Ally.Position.Distance(target) <= SkillRules.PulseRange;

        public bool CanUse(Skill skill)
        {
            if (State != Phase.Player || Energy < SkillRules.Cost(skill)) return false;
            if (skill == Skill.Pulse) return InPulseRange(Enemy.Position);
            if (skill == Skill.Recover) return Ally.HP < Ally.MaxHP;
            return skill == Skill.Guard;
        }

        public void Use(Skill skill)
        {
            if (!CanUse(skill)) return;
            Energy -= SkillRules.Cost(skill);
            if (skill == Skill.Pulse)
            {
                Strike("Pulso", SkillRules.PulseDamage);
                return;
            }
            if (skill == Skill.Guard)
            {
                guarding = true;
                Result = "Guardia";
            }
            else
            {
                int before = Ally.HP;
                Ally.Heal(SkillRules.Healing);
                Result = "Cura +" + (Ally.HP - before) + " HP";
            }
            State = Phase.Enemy;
        }

        public void EndTurn()
        {
            if (State != Phase.Player) return;
            Result = "Espera";
            State = Phase.Enemy;
        }

        public void EnemyTurn()
        {
            if (State != Phase.Enemy) return;
            if (!Stationary) Approach();
            if (Ally.Position.Distance(Enemy.Position) == 1)
            {
                int before = Ally.HP;
                Ally.Hit(System.Math.Max(0, Enemy.Damage - (guarding ? SkillRules.GuardReduction : 0)));
                Result += "   /   Recibes " + (before - Ally.HP) + " de daño";
            }
            else Result += Stationary ? "   /   Enemigo fijo" : "   /   Enemigo avanza";
            if (Ally.HP == 0) { State = Phase.Defeat; return; }
            Energy = System.Math.Min(SkillRules.MaxEnergy, Energy + 1);
            Round++;
            BeginRound();
        }

        void Approach()
        {
            var paths = new Pathfinding(Grid, Enemy.Position, Ally.Position, SandboxBoard.Size * SandboxBoard.Size);
            List<GridCell> best = null;
            foreach (var next in Grid.Neighbors(Ally.Position))
            {
                if (!paths.Contains(next)) continue;
                var route = paths.Route(next);
                if (best == null || route.Count < best.Count) best = route;
            }
            if (best != null && best.Count > 0)
                Enemy.Position = best[System.Math.Min(Enemy.Move, best.Count) - 1];
        }
    }
}
