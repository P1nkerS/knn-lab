namespace KnnLab.Core
{
    public enum Behavior
    {
        Flee,
        Wait,
        Attack
    }

    public static class Combat
    {
        public static Behavior Decide(double aggression)
        {
            if (aggression < 25)
            {
                return Behavior.Flee;
            }

            return aggression >= 65 ? Behavior.Attack : Behavior.Wait;
        }
    }
}
