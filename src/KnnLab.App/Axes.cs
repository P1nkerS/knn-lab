namespace KnnLab.App
{
    public record Axes(int MinX, int MinY, int Range)
    {
        public static readonly Axes Nuts = new Axes(24, 16, 16);
        public static readonly Axes Combat = new Axes(0, 0, 100);
    }
}
