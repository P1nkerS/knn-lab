namespace KnnLab.Core
{
    public static class Knn
    {
        public static SearchResult<Nut> Find(IReadOnlyList<Nut> nuts, double length, double width, int k)
        {
            CheckSize(length, width);
            foreach (Nut nut in nuts)
            {
                CheckSize(nut.Length, nut.Width);
                if (!Enum.IsDefined(nut.Kind))
                {
                    throw new ArgumentException("Неизвестный вид ореха.", nameof(nuts));
                }
            }

            return Search(nuts, length, width, k);
        }


        public static SearchResult<Encounter> Find(IReadOnlyList<Encounter> encounters, double hp, double distance, int k)
        {
            CheckSituation(hp, distance);
            foreach (Encounter item in encounters)
            {
                CheckSituation(item.HP, item.Distance);
                if (item.Aggression < 0 || item.Aggression > 100)
                {
                    throw new ArgumentException("Агрессия должна быть от 0 до 100.", nameof(encounters));
                }
            }

            return Search(encounters, hp, distance, k);
        }


        public static Vote Classify(SearchResult<Nut> result)
        {
            int walnuts = result.Neighbors.Count(item => item.Sample.Kind == NutKind.Walnut);
            return new Vote(walnuts, result.Neighbors.Count - walnuts);
        }


        public static double? PredictAggression(SearchResult<Encounter> result)
        {
            if (result.Neighbors.Count == 0)
            {
                return null;
            }

            return result.Neighbors.Average(item => item.Sample.Aggression);
        }


        private static SearchResult<T> Search<T>(IReadOnlyList<T> samples, double x, double y, int k) where T : Sample
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(k, 1);
            HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);
            List<Neighbor<T>> ranked = new List<Neighbor<T>>(samples.Count);

            foreach (T sample in samples)
            {
                if (string.IsNullOrWhiteSpace(sample.Id) || !ids.Add(sample.Id))
                {
                    throw new ArgumentException("У каждой точки должен быть свой непустой ID.", nameof(samples));
                }

                double distance = double.Hypot(x - sample.X, y - sample.Y);
                ranked.Add(new Neighbor<T>(sample, distance));
            }

            ranked.Sort((left, right) =>
            {
                int order = left.Distance.CompareTo(right.Distance);
                return order != 0 ? order : string.CompareOrdinal(left.Sample.Id, right.Sample.Id);
            });
            return new SearchResult<T>(ranked, k);
        }


        private static void CheckSize(double length, double width)
        {
            if (!double.IsFinite(length) || !double.IsFinite(width) || length <= 0 || width <= 0)
            {
                throw new ArgumentException("Длина и ширина должны быть положительными числами.");
            }
        }


        private static void CheckSituation(double hp, double distance)
        {
            if (!double.IsFinite(hp) || hp < 0 || hp > 100 ||
                !double.IsFinite(distance) || distance < 0 || distance > 100)
            {
                throw new ArgumentException("HP и дистанция должны быть от 0 до 100.");
            }
        }
    }
}
