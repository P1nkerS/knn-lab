using System.Windows;
using KnnLab.Core;

namespace KnnLab.App
{
    public partial class MainWindow
    {
        private void PrepareReplay<T>(SearchResult<T> result, Func<T, string> target) where T : Sample
        {
            replay = new SearchReplay(result.Ranked.Count);
            drawFrame = () => DrawFrame(result, target);
            drawFrame();
        }


        private void DrawFrame<T>(SearchResult<T> result, Func<T, string> target) where T : Sample
        {
            bool empty = result.Ranked.Count == 0;
            bool final = !empty && replay.Stage == SearchStage.Result;
            VotePanel.Visibility = AggressionPanel.Visibility = final ? Visibility.Visible : Visibility.Collapsed;
            Explanation.Visibility = final ? Visibility.Collapsed : Visibility.Visible;
            Timeline.ValueChanged -= Seek;
            Timeline.Maximum = Math.Max(1, replay.Total);
            Timeline.Value = replay.Step;
            Timeline.ValueChanged += Seek;
            Progress.Text = final ? "Итог" : $"Шаг {replay.Step} из {replay.Total}";
            BackButton.IsEnabled = replay.Step > 1;
            FinishButton.IsEnabled = !empty && !final;
            Timeline.IsEnabled = PlayButton.IsEnabled = NextButton.IsEnabled = !empty;

            Plot.Draw(result, QueryPoint, replay);
            if (empty)
            {
                StageTitle.Text = "Нет точек";
                Formula.Text = "Добавьте точку или нажмите «Сбросить», чтобы вернуть исходный пример.";
                Table.ItemsSource = null;
                TableTitle.Text = "Точки";
                Radius.Text = Progress.Text = "";
                return;
            }

            bool computing = replay.CurrentIndex >= 0;
            IReadOnlyList<Neighbor<T>> rows = computing ? result.InputOrder : result.Ranked;
            int k = result.Neighbors.Count;
            string separator = CombatTab.IsSelected ? " / " : " × ";
            Table.ItemsSource = rows.Select((item, index) => new
            {
                Rank = replay.ShowNeighbors && index < k ? (index + 1).ToString() : "",
                Point = item.Sample,
                item.Sample.Id,
                Position = item.Sample.X + separator + item.Sample.Y,
                Value = target(item.Sample),
                Distance = index < replay.KnownCount ? item.Distance.ToString("0.##") : "",
                Active = index == replay.CurrentIndex
            }).ToList();
            Table.ScrollIntoView(Table.Items[computing ? replay.CurrentIndex : 0]);

            if (replay.ShowNeighbors)
            {
                TableTitle.Text = $"Ближайшие точки   {k} из {rows.Count}";
                Radius.Text = $"Радиус {result.Neighbors[^1].Distance:0.##}    Поиск {searchTime.Elapsed.TotalMilliseconds:0.###} мс";
            }
            else
            {
                TableTitle.Text = computing ? "Исходный порядок" : "По возрастанию расстояния";
                Radius.Text = $"Вычислено расстояний   {replay.KnownCount} из {rows.Count}";
            }

            if (computing)
            {
                Neighbor<T> current = rows[replay.CurrentIndex];
                ExplainDistance(current.Sample, current.Distance);
            }
            else if (replay.Stage == SearchStage.Sort)
            {
                StageTitle.Text = "Сортируем по расстоянию";
                Formula.Text = "Ближайшие точки идут первыми. При равных расстояниях сравниваем ID.";
            }
            else if (replay.Stage == SearchStage.Select)
            {
                StageTitle.Text = $"Берём первые {k} из {rows.Count}";
                ExplainSelection(result, target);
            }
        }


        private void ExplainSelection<T>(SearchResult<T> result, Func<T, string> target) where T : Sample
        {
            if (CombatTab.IsSelected)
            {
                Formula.Text = "Сумму значений агрессии делим на число соседей.\n" + Average.Text;
                return;
            }

            if (result.Neighbors.Count > 5)
            {
                Formula.Text = "Каждый сосед даёт один голос за свой вид ореха. Сравним число голосов.";
                return;
            }

            IEnumerable<string> votes = result.Neighbors.GroupBy(item => target(item.Sample))
                .Select(group => group.Key + " — " + string.Join(", ", group.Select(item => item.Sample.Id)));
            Formula.Text = "Голоса соседей\n" + string.Join("\n", votes);
        }


        private void ExplainDistance(Sample sample, double distance)
        {
            Point q = QueryPoint;
            StageTitle.Text = $"Расстояние до точки {sample.Id}";
            Formula.Text = $"d = √(({q.X} − {sample.X})² + ({q.Y} − {sample.Y})²)";
            if (replay.Stage == SearchStage.Distance)
            {
                double dx = q.X - sample.X;
                double dy = q.Y - sample.Y;
                string sign = distance == Math.Round(distance, 2) ? "=" : "≈";
                Formula.Text += $"\nd = √({dx * dx:0.####} + {dy * dy:0.####}) {sign} {distance:0.##}";
            }
        }


        private void Advance()
        {
            replay.Next();
            if (replay.Stage == SearchStage.Result)
            {
                Pause();
            }

            drawFrame?.Invoke();
        }


        private void TogglePlay(object sender, RoutedEventArgs args)
        {
            if (timer.IsEnabled)
            {
                Pause();
                return;
            }

            if (replay.Stage == SearchStage.Result)
            {
                Advance();
            }

            timer.Start();
            PlayButton.Content = "Пауза";
        }


        private void Pause()
        {
            timer.Stop();
            PlayButton.Content = "Пуск";
        }


        private void Next(object sender, RoutedEventArgs args)
        {
            Pause();
            Advance();
        }


        private void Back(object sender, RoutedEventArgs args)
        {
            JumpTo(replay.Step - 1);
        }


        private void Finish(object sender, RoutedEventArgs args)
        {
            JumpTo(replay.Total);
        }


        private void Seek(object sender, RoutedPropertyChangedEventArgs<double> args)
        {
            JumpTo((int)Math.Round(args.NewValue));
        }


        private void JumpTo(int step)
        {
            Pause();
            replay.MoveTo(step);
            drawFrame?.Invoke();
        }
    }
}
