namespace KnnLab.Core
{
    public record Neighbor<T>(T Sample, double Distance) where T : Sample;

    public class SearchResult<T> where T : Sample
    {
        public IReadOnlyList<Neighbor<T>> Ranked { get; }
        public IReadOnlyList<Neighbor<T>> Neighbors { get; }


        internal SearchResult(List<Neighbor<T>> ranked, int k)
        {
            Ranked = ranked.AsReadOnly();
            Neighbors = ranked.Take(k).ToList().AsReadOnly();
        }
    }


    public record Vote(int Walnuts, int Pecans)
    {
        public NutKind? Prediction => Walnuts == Pecans ? null :
            Walnuts > Pecans ? NutKind.Walnut : NutKind.Pecan;
    }
}
