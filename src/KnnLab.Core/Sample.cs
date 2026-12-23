namespace KnnLab.Core
{
    public enum NutKind
    {
        Walnut,
        Pecan
    }

    public abstract record Sample(string Id)
    {
        public abstract double X { get; }
        public abstract double Y { get; }
    }

    public record Nut(string Id, double Length, double Width, NutKind Kind) : Sample(Id)
    {
        public override double X => Length;
        public override double Y => Width;
    }

    public record Encounter(string Id, double HP, double Distance, int Aggression) : Sample(Id)
    {
        public override double X => HP;
        public override double Y => Distance;
    }
}
