namespace KnnLab.Core
{
    public class SampleSet<T> where T : Sample
    {
        private readonly IReadOnlyList<T> original;
        private readonly List<T> samples = new List<T>();
        private int k;

        public IReadOnlyList<T> Points { get; }
        public int K
        {
            get => k;
            set => k = Math.Clamp(value, 1, Math.Max(1, samples.Count));
        }


        public SampleSet(IReadOnlyList<T> original)
        {
            this.original = original;
            Points = samples.AsReadOnly();
            Reset();
        }


        public string NextId()
        {
            HashSet<string> ids = samples.Select(item => item.Id).ToHashSet();
            for (char letter = 'A'; letter <= 'Z'; letter++)
            {
                if (!ids.Contains(letter.ToString()))
                {
                    return letter.ToString();
                }
            }

            int number = 1;
            while (ids.Contains(number.ToString()))
            {
                number++;
            }

            return number.ToString();
        }


        public void Save(T sample)
        {
            int index = samples.FindIndex(item => item.Id == sample.Id);
            if (index < 0)
            {
                samples.Add(sample);
            }
            else
            {
                samples[index] = sample;
            }
        }


        public void Remove(string id)
        {
            samples.RemoveAll(item => item.Id == id);
            if (k > samples.Count)
            {
                K = samples.Count;
            }
        }


        public void Reset()
        {
            samples.Clear();
            samples.AddRange(original);
            K = Example.K;
        }
    }
}
