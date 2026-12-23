namespace KnnLab.Core
{
    public record Neighbor<T>(T Sample, double Distance) where T : Sample;

    public class SearchResult<T> where T : Sample
    {
        public IReadOnlyList<Neighbor<T>> InputOrder { get; }
        public IReadOnlyList<Neighbor<T>> Ranked { get; }
        public IReadOnlyList<Neighbor<T>> Neighbors { get; }


        internal SearchResult(List<Neighbor<T>> distances, int k)
        {
            InputOrder = distances.AsReadOnly();
            Ranked = distances.OrderBy(item => item.Distance)
                              .ThenBy(item => item.Sample.Id, StringComparer.Ordinal)
                              .ToList().AsReadOnly();
            Neighbors = Ranked.Take(k).ToList().AsReadOnly();
        }
    }


    public record Vote(int Walnuts, int Pecans)
    {
        public NutKind? Prediction => Walnuts == Pecans ? null :
            Walnuts > Pecans ? NutKind.Walnut : NutKind.Pecan;
    }
}
