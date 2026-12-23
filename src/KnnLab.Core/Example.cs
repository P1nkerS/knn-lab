namespace KnnLab.Core
{
    public static class Example
    {
        public const int K = 3;

        public static IReadOnlyList<Nut> Nuts { get; } = Array.AsReadOnly(new Nut[]
        {
            new Nut("A", 32, 25, NutKind.Walnut),
            new Nut("B", 34, 24, NutKind.Pecan),
            new Nut("C", 29, 24, NutKind.Walnut),
            new Nut("D", 35, 20, NutKind.Pecan),
            new Nut("E", 38, 19, NutKind.Pecan),
            new Nut("F", 37, 22, NutKind.Pecan),
            new Nut("G", 26, 22, NutKind.Walnut),
            new Nut("H", 26, 26, NutKind.Walnut),
            new Nut("I", 27, 30, NutKind.Walnut),
            new Nut("J", 28, 28, NutKind.Walnut),
            new Nut("K", 31, 30, NutKind.Walnut),
            new Nut("L", 34, 29, NutKind.Walnut),
            new Nut("M", 37, 28, NutKind.Walnut),
            new Nut("N", 27, 19, NutKind.Pecan),
            new Nut("O", 29, 18, NutKind.Pecan),
            new Nut("P", 32, 18, NutKind.Pecan),
            new Nut("Q", 35, 17, NutKind.Pecan),
            new Nut("R", 38, 25, NutKind.Pecan),
            new Nut("S", 29, 20, NutKind.Pecan),
            new Nut("T", 25, 28, NutKind.Walnut)
        });

        public static IReadOnlyList<Encounter> Encounters { get; } = Array.AsReadOnly(new Encounter[]
        {
            new Encounter("A", 5, 5, 2),
            new Encounter("B", 25, 5, 14),
            new Encounter("C", 50, 5, 55),
            new Encounter("D", 75, 5, 86),
            new Encounter("E", 95, 5, 98),

            new Encounter("F", 5, 25, 8),
            new Encounter("G", 25, 25, 20),
            new Encounter("H", 50, 25, 48),
            new Encounter("I", 75, 25, 72),
            new Encounter("J", 95, 25, 86),

            new Encounter("K", 5, 50, 10),
            new Encounter("L", 25, 50, 18),
            new Encounter("M", 50, 50, 38),
            new Encounter("N", 75, 50, 55),
            new Encounter("O", 95, 50, 65),

            new Encounter("P", 5, 75, 8),
            new Encounter("Q", 25, 75, 14),
            new Encounter("R", 50, 75, 26),
            new Encounter("S", 75, 75, 40),
            new Encounter("T", 95, 75, 50),

            new Encounter("U", 5, 95, 5),
            new Encounter("V", 25, 95, 10),
            new Encounter("W", 50, 95, 18),
            new Encounter("X", 75, 95, 26),
            new Encounter("Y", 95, 95, 32)
        });
    }
}
