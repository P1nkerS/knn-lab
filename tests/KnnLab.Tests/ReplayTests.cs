using KnnLab.Core;
using Xunit;

namespace KnnLab.Tests
{
    public class ReplayTests
    {
        [Fact]
        public void ReplayUsesTheSameDistancesBeforeAndAfterSorting()
        {
            Nut[] nuts = { Example.Nuts[2], Example.Nuts[0], Example.Nuts[1] };

            SearchResult<Nut> result = Knn.Find(nuts, 32, 24, 2);

            Assert.Equal("CAB", string.Concat(result.InputOrder.Select(item => item.Sample.Id)));
            Assert.Equal("ABC", string.Concat(result.Ranked.Select(item => item.Sample.Id)));
            Assert.Same(result.InputOrder[1], result.Neighbors[0]);
            Assert.Same(result.InputOrder[0], result.Ranked[2]);
        }


        [Theory]
        [InlineData(1, SearchStage.Substitute, 0, 0, false)]
        [InlineData(2, SearchStage.Distance, 0, 1, false)]
        [InlineData(3, SearchStage.Substitute, 1, 1, false)]
        [InlineData(4, SearchStage.Distance, 1, 2, false)]
        [InlineData(5, SearchStage.Sort, -1, 2, false)]
        [InlineData(6, SearchStage.Select, -1, 2, true)]
        [InlineData(7, SearchStage.Result, -1, 2, true)]
        public void StepDeterminesVisibleData(int step, SearchStage stage, int current, int known, bool selected)
        {
            SearchReplay replay = new SearchReplay(2);
            replay.MoveTo(step);

            Assert.Equal(stage, replay.Stage);
            Assert.Equal(current, replay.CurrentIndex);
            Assert.Equal(known, replay.KnownCount);
            Assert.Equal(selected, replay.ShowNeighbors);
        }


        [Fact]
        public void NextRestartsAfterTheResult()
        {
            SearchReplay replay = new SearchReplay(Example.Encounters.Count);
            Assert.Equal(SearchStage.Result, replay.Stage);
            Assert.Equal(53, replay.Total);
            replay.Next();
            Assert.Equal(1, replay.Step);
            replay.Next();
            Assert.Equal(SearchStage.Distance, replay.Stage);
            replay.MoveTo(replay.Total);
            Assert.Equal(SearchStage.Result, replay.Stage);
        }


        [Fact]
        public void EmptySetHasNoSteps()
        {
            SearchReplay replay = new SearchReplay(0);
            replay.Next();

            Assert.Equal(0, replay.Total);
            Assert.Equal(0, replay.Step);
            Assert.Equal(-1, replay.CurrentIndex);
            Assert.Equal(SearchStage.Result, replay.Stage);
        }
    }
}
