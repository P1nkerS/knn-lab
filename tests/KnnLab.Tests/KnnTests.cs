using KnnLab.Core;
using Xunit;

namespace KnnLab.Tests
{
    public class KnnTests
    {
        [Fact]
        public void ThreeNeighborsGiveTwoWalnuts()
        {
            SearchResult<Nut> result = Knn.Find(Example.Nuts, 32, 24, Example.K);
            Vote vote = Knn.Classify(result);

            Assert.Equal(new[] { "A", "B", "C" }, result.Neighbors.Select(item => item.Sample.Id));
            Assert.Equal(2, vote.Walnuts);
            Assert.Equal(1, vote.Pecans);
            Assert.Equal(NutKind.Walnut, vote.Prediction);
        }


        [Fact]
        public void FiveNeighborsGivePecan()
        {
            SearchResult<Nut> result = Knn.Find(Example.Nuts, 32, 24, 5);
            Vote vote = Knn.Classify(result);

            Assert.Equal(3, vote.Pecans);
            Assert.Equal(NutKind.Pecan, vote.Prediction);
        }


        [Fact]
        public void TiedVoteHasNoWinner()
        {
            SearchResult<Nut> result = Knn.Find(Example.Nuts, 32, 24, 2);
            Vote vote = Knn.Classify(result);

            Assert.Null(vote.Prediction);
            Assert.Equal(1, vote.Walnuts);
            Assert.Equal(1, vote.Pecans);
        }


        [Fact]
        public void ExactMatchComesFirst()
        {
            SearchResult<Nut> result = Knn.Find(Example.Nuts, 35, 20, 1);

            Neighbor<Nut> nearest = Assert.Single(result.Neighbors);
            Assert.Equal("D", nearest.Sample.Id);
            Assert.Equal(0, nearest.Distance);
            Assert.Equal(NutKind.Pecan, Knn.Classify(result).Prediction);
        }


        [Fact]
        public void EqualDistancesUseIdRegardlessOfInputOrder()
        {
            Nut[] nuts = { Example.Nuts[1], Example.Nuts[0] };

            SearchResult<Nut> result = Knn.Find(nuts, 33, 24.5, 1);

            Assert.Equal("A", Assert.Single(result.Neighbors).Sample.Id);
            Assert.Equal("B", nuts[0].Id);
        }


        [Fact]
        public void CloseDistancesAreSortedBeforeRounding()
        {
            Nut[] nuts =
            {
                new Nut("A", 32, 25.004, NutKind.Walnut),
                new Nut("B", 32, 25.001, NutKind.Pecan)
            };

            SearchResult<Nut> result = Knn.Find(nuts, 32, 24, 1);

            Assert.Equal("B", Assert.Single(result.Neighbors).Sample.Id);
        }


        [Fact]
        public void LargeKUsesOnlyAvailableNuts()
        {
            SearchResult<Nut> result = Knn.Find(Example.Nuts, 32, 24, 100);

            Assert.Equal(20, result.Neighbors.Count);
        }


        [Fact]
        public void NoSamplesGiveNoPredictions()
        {
            SearchResult<Nut> result = Knn.Find(Array.Empty<Nut>(), 32, 24, 3);

            Assert.Empty(result.Ranked);
            Assert.Empty(result.Neighbors);
            Assert.Null(Knn.Classify(result).Prediction);
        }


        [Theory]
        [InlineData(2, "AB", 0.2)]
        [InlineData(3, "ABC", 0.3)]
        public void ControlExampleMatchesP03(int k, string ids, double radius)
        {
            Nut[] points =
            {
                new Nut("D", 0.7, 0.8, NutKind.Pecan),
                new Nut("C", 0.1, 0.4, NutKind.Walnut),
                new Nut("B", 0.6, 0.4, NutKind.Pecan),
                new Nut("A", 0.4, 0.5, NutKind.Walnut)
            };

            SearchResult<Nut> result = Knn.Find(points, 0.4, 0.4, k);

            Assert.Equal(ids, string.Concat(result.Neighbors.Select(item => item.Sample.Id)));
            Assert.Equal(radius, result.Neighbors[^1].Distance, 10);
            Assert.Equal(0.5, result.Ranked[3].Distance, 10);
        }


        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void RejectsNonPositiveK(int k)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Knn.Find(Example.Nuts, 32, 24, k));
        }


        [Theory]
        [InlineData(double.NaN, 24)]
        [InlineData(32, double.PositiveInfinity)]
        [InlineData(0, 24)]
        [InlineData(32, -1)]
        public void RejectsInvalidQuery(double length, double width)
        {
            Assert.Throws<ArgumentException>(() => Knn.Find(Example.Nuts, length, width, 3));
        }


        [Theory]
        [InlineData("", 25)]
        [InlineData("A", double.NaN)]
        public void RejectsInvalidSample(string id, double width)
        {
            Nut nut = new Nut(id, 32, width, NutKind.Walnut);

            Assert.Throws<ArgumentException>(() => Knn.Find(new[] { nut }, 32, 24, 1));
        }


        [Fact]
        public void RejectsUnknownNutKind()
        {
            Nut nut = new Nut("A", 32, 25, (NutKind)42);

            Assert.Throws<ArgumentException>(() => Knn.Find(new[] { nut }, 32, 24, 1));
        }


        [Fact]
        public void RejectsDuplicateId()
        {
            Nut nut = Example.Nuts[0];

            Assert.Throws<ArgumentException>(() => Knn.Find(new[] { nut, nut }, 32, 24, 1));
        }
    }
}
