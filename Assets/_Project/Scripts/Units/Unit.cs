namespace ProjectDoll
{
    public sealed class Unit
    {
        public GridCell Position { get; internal set; }
        public int HP { get; private set; }
        public readonly int MaxHP, Damage, Move;

        public Unit(GridCell start, int hp, int damage, int move)
        {
            Position = start;
            HP = MaxHP = hp;
            Damage = damage;
            Move = move;
        }

        internal void Heal(int amount) => HP = System.Math.Min(MaxHP, HP + amount);
        internal void Hit(int damage) => HP = System.Math.Max(0, HP - damage);
    }
}
