using KnnLab.Core;
using Xunit;

namespace KnnLab.Tests
{
    public class AggressionTests
    {
        [Theory]
        [InlineData(90, 10, "EDJ", 90)]
        [InlineData(10, 10, "ABF", 8)]
        [InlineData(90, 90, "YTX", 36)]
        public void ThreeNeighborsPredictAggression(int hp, int distance, string ids, int aggression)
        {
            SearchResult<Encounter> result = Knn.Find(Example.Encounters, hp, distance, 3);

            Assert.Equal(ids, string.Concat(result.Neighbors.Select(item => item.Sample.Id)));
            Assert.Equal(aggression, Knn.PredictAggression(result));
        }


        [Theory]
        [InlineData(0, Behavior.Flee)]
        [InlineData(24.99, Behavior.Flee)]
        [InlineData(25, Behavior.Wait)]
        [InlineData(64.99, Behavior.Wait)]
        [InlineData(65, Behavior.Attack)]
        [InlineData(100, Behavior.Attack)]
        public void ActionFollowsUnroundedAggression(double aggression, Behavior expected)
        {
            Assert.Equal(expected, Combat.Decide(aggression));
        }


        [Fact]
        public void PredictionUsesOnlySelectedNeighbors()
        {
            SearchResult<Encounter> result = Knn.Find(Example.Encounters, 95, 5, 1);

            Assert.Equal(25, result.Ranked.Count);
            Assert.Equal(0, Assert.Single(result.Neighbors).Distance);
            Assert.Equal(98, Knn.PredictAggression(result));
        }


        [Fact]
        public void AggressionDoesNotAffectDistance()
        {
            Encounter[] situations =
            {
                new Encounter("A", 10, 20, 99),
                new Encounter("B", 10, 30, 0)
            };

            SearchResult<Encounter> result = Knn.Find(situations, 10, 21, 5);

            Assert.Equal("A", result.Neighbors[0].Sample.Id);
            Assert.Equal(49.5, Knn.PredictAggression(result));
        }


        [Fact]
        public void EmptySetHasNoPrediction()
        {
            SearchResult<Encounter> result = Knn.Find(Array.Empty<Encounter>(), 0, 100, 1);

            Assert.Null(Knn.PredictAggression(result));
        }


        [Theory]
        [InlineData(-1, 0)]
        [InlineData(0, 101)]
        [InlineData(double.NaN, 0)]
        [InlineData(100, double.PositiveInfinity)]
        public void RejectsInvalidSituation(double hp, double distance)
        {
            Assert.Throws<ArgumentException>(() => Knn.Find(Example.Encounters, hp, distance, 1));
        }


        [Theory]
        [InlineData(-1)]
        [InlineData(101)]
        public void RejectsInvalidAggression(int aggression)
        {
            Encounter situation = new Encounter("A", 100, 0, aggression);

            Assert.Throws<ArgumentException>(() => Knn.Find(new[] { situation }, 100, 0, 1));
        }
    }
}
