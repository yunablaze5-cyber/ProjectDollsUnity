namespace ProjectDoll
{
    public enum Skill { Pulse, Guard, Recover }

    public static class SkillRules
    {
        public const int MaxEnergy = 6;
        public const int PulseRange = 4;
        public const int PulseDamage = 10;
        public const int Healing = 8;
        public const int GuardReduction = 4;

        public static int Cost(Skill skill)
        {
            switch (skill)
            {
                case Skill.Pulse: return 3;
                case Skill.Guard: return 1;
                case Skill.Recover: return 2;
                default: throw new System.ArgumentOutOfRangeException(nameof(skill));
            }
        }
    }
}
