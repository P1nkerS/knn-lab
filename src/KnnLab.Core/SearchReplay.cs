namespace KnnLab.Core
{
    public enum SearchStage
    {
        Substitute,
        Distance,
        Sort,
        Select,
        Result
    }


    public class SearchReplay
    {
        private readonly int count;

        public int Step { get; private set; }
        public int Total { get; }
        public SearchStage Stage { get; private set; }
        public int CurrentIndex { get; private set; }
        public int KnownCount { get; private set; }
        public bool ShowNeighbors => Stage == SearchStage.Select || Stage == SearchStage.Result;


        public SearchReplay(int count)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            this.count = count;
            Total = count == 0 ? 0 : count * 2 + 3;
            MoveTo(Total);
        }


        public void Next()
        {
            MoveTo(Step == Total ? 1 : Step + 1);
        }


        public void MoveTo(int step)
        {
            if (count == 0)
            {
                Stage = SearchStage.Result;
                CurrentIndex = -1;
                return;
            }

            Step = Math.Clamp(step, 1, Total);
            if (Step <= count * 2)
            {
                CurrentIndex = (Step - 1) / 2;
                KnownCount = Step / 2;
                Stage = Step % 2 == 1 ? SearchStage.Substitute : SearchStage.Distance;
                return;
            }

            CurrentIndex = -1;
            KnownCount = count;
            Stage = (Total - Step) switch
            {
                2 => SearchStage.Sort,
                1 => SearchStage.Select,
                _ => SearchStage.Result
            };
        }
    }
}
