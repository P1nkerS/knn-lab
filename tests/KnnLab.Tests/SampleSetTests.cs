using KnnLab.Core;
using Xunit;

namespace KnnLab.Tests
{
    public class SampleSetTests
    {
        [Fact]
        public void EditingANeighborChangesTheVoteUntilReset()
        {
            SampleSet<Nut> set = new SampleSet<Nut>(Example.Nuts);
            set.Save(new Nut("A", 32, 24, NutKind.Pecan));

            SearchResult<Nut> result = Knn.Find(set.Points, 32, 24, set.K);
            Assert.Equal(0, result.Neighbors[0].Distance);
            Assert.Equal(NutKind.Pecan, Knn.Classify(result).Prediction);
            Assert.Equal(20, set.Points.Count);
            Assert.Equal(NutKind.Walnut, Example.Nuts[0].Kind);

            set.Remove("C");
            set.K = 1;
            set.Reset();
            Assert.Equal(Example.K, set.K);
            Assert.Equal(Example.Nuts, set.Points);
        }


        [Fact]
        public void AddedSituationCanBecomeTheNearestNeighbor()
        {
            SampleSet<Encounter> set = new SampleSet<Encounter>(Example.Encounters);
            set.Save(new Encounter(set.NextId(), 90, 10, 7));
            set.K = 1;

            SearchResult<Encounter> result = Knn.Find(set.Points, 90, 10, set.K);
            Assert.Equal("Z", result.Neighbors[0].Sample.Id);
            Assert.Equal(7, Knn.PredictAggression(result));

            set.Save(new Encounter(set.NextId(), 0, 0, 0));
            Assert.Equal("2", set.NextId());
            set.Remove("B");
            Assert.Equal("B", set.NextId());
        }


        [Fact]
        public void RemovingAllPointsKeepsTheSetUsable()
        {
            SampleSet<Nut> set = new SampleSet<Nut>(Example.Nuts);
            set.K = set.Points.Count;
            set.Remove("A");
            Assert.Equal(19, set.K);

            foreach (Nut nut in Example.Nuts)
            {
                set.Remove(nut.Id);
            }

            Assert.Empty(Knn.Find(set.Points, 32, 24, set.K).Neighbors);
            set.Save(new Nut(set.NextId(), 32, 24, NutKind.Walnut));
            Assert.Equal(1, set.K);
            Assert.Single(Knn.Find(set.Points, 32, 24, set.K).Neighbors);
        }
    }
}
