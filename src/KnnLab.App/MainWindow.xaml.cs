using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using KnnLab.Core;

namespace KnnLab.App
{
    public partial class MainWindow : Window
    {
        private static readonly Point NutStart = new Point(32, 24);
        private static readonly Point CombatStart = new Point(90, 10);
        private Point nutQuery = NutStart;
        private Point combatQuery = CombatStart;
        private int nutK = Example.K;
        private int combatK = Example.K;
        private Point QueryPoint => CombatTab.IsSelected ? combatQuery : nutQuery;


        public MainWindow()
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
            InitializeComponent();
            Modes.SelectionChanged += (sender, args) => ShowMode();
            ShowMode();
        }


        private void ShowMode()
        {
            bool combat = CombatTab.IsSelected;
            Plot.SetAxes(combat);
            NutLegend.Visibility = combat ? Visibility.Collapsed : Visibility.Visible;
            CombatLegend.Visibility = combat ? Visibility.Visible : Visibility.Collapsed;
            Coordinates.Header = combat ? "HP / м" : "Размер, мм";
            Target.Header = combat ? "Агрессия" : "Вид";
            int count = combat ? Example.Encounters.Count : Example.Nuts.Count;

            CountBox.SelectionChanged -= ChangeK;
            CountBox.ItemsSource = Enumerable.Range(1, count);
            CountBox.SelectedItem = combat ? combatK : nutK;
            CountBox.SelectionChanged += ChangeK;
            ShowResult();
        }


        private void ChangeK(object sender, SelectionChangedEventArgs args)
        {
            if (CombatTab.IsSelected)
            {
                combatK = (int)CountBox.SelectedItem;
            }
            else
            {
                nutK = (int)CountBox.SelectedItem;
            }

            ShowResult();
        }


        private void Reset(object sender, RoutedEventArgs args)
        {
            if (CombatTab.IsSelected)
            {
                combatQuery = CombatStart;
                combatK = Example.K;
            }
            else
            {
                nutQuery = NutStart;
                nutK = Example.K;
            }

            ShowMode();
        }


        private void StartMove(object sender, MouseButtonEventArgs args)
        {
            Plot.Focus();
            Plot.CaptureMouse();
            SetQuery(Plot.ReadPoint(args.GetPosition(Plot)));
        }


        private void Drag(object sender, MouseEventArgs args)
        {
            if (Plot.IsMouseCaptured && args.LeftButton == MouseButtonState.Pressed)
            {
                SetQuery(Plot.ReadPoint(args.GetPosition(Plot)));
            }
        }


        private void EndMove(object sender, MouseButtonEventArgs args)
        {
            Plot.ReleaseMouseCapture();
        }


        private void MoveByKey(object sender, KeyEventArgs args)
        {
            Point point = QueryPoint;
            switch (args.Key)
            {
                case Key.Left: point.X--; break;
                case Key.Right: point.X++; break;
                case Key.Up: point.Y++; break;
                case Key.Down: point.Y--; break;
                default: return;
            }

            SetQuery(point);
            args.Handled = true;
        }


        private void SetQuery(Point point)
        {
            point = Plot.Limit(point);
            if (point == QueryPoint)
            {
                return;
            }

            if (CombatTab.IsSelected)
            {
                combatQuery = point;
            }
            else
            {
                nutQuery = point;
            }

            ShowResult();
        }


        private void ShowResult()
        {
            if (CombatTab.IsSelected)
            {
                SearchResult<Encounter> result = Knn.Find(Example.Encounters, combatQuery.X, combatQuery.Y, combatK);
                Query.Text = $"HP {combatQuery.X} %     Дистанция {combatQuery.Y} м";
                if (Knn.PredictAggression(result) is not double aggression)
                {
                    Aggression.Text = "Нет данных";
                    Average.Text = "";
                    return;
                }

                Aggression.Text = $"{aggression:0.##} %   {ActionName(Combat.Decide(aggression))}";
                IEnumerable<int> values = result.Neighbors.Select(item => item.Sample.Aggression);
                string sum = combatK <= 5 ? "(" + string.Join(" + ", values) + ")" : values.Sum().ToString();
                Average.Text = $"{sum} / {combatK}";
                ShowNeighbors(result, item => item.Aggression + " %");
            }
            else
            {
                SearchResult<Nut> result = Knn.Find(Example.Nuts, nutQuery.X, nutQuery.Y, nutK);
                Query.Text = $"Орех {nutQuery.X} × {nutQuery.Y} мм";
                Vote vote = Knn.Classify(result);
                Kind.Text = vote.Prediction is NutKind kind ? NutName(kind) : "Ничья";
                Votes.Text = $"{vote.Walnuts} из {nutK}  ({(double)vote.Walnuts / nutK:0.#%})\n"
                           + $"{vote.Pecans} из {nutK}  ({(double)vote.Pecans / nutK:0.#%})";
                ShowNeighbors(result, item => NutName(item.Kind));
            }
        }


        private void ShowNeighbors<T>(SearchResult<T> result, Func<T, string> target) where T : Sample
        {
            Plot.Draw(result, QueryPoint);
            TableTitle.Text = $"Ближайшие точки   {result.Neighbors.Count} из {result.Ranked.Count}";
            string separator = CombatTab.IsSelected ? " / " : " × ";
            Table.ItemsSource = result.Ranked.Select((item, index) => new
            {
                Rank = index < result.Neighbors.Count ? (index + 1).ToString() : "",
                item.Sample.Id,
                Position = item.Sample.X + separator + item.Sample.Y,
                Value = target(item.Sample),
                Distance = item.Distance.ToString("0.##")
            }).ToList();
            Table.ScrollIntoView(Table.Items[0]);
            Radius.Text = $"Радиус до последнего соседа   {result.Neighbors[^1].Distance:0.##}";
        }


        private static string ActionName(Behavior behavior)
        {
            return behavior switch
            {
                Behavior.Flee => "Убегает",
                Behavior.Attack => "Атакует",
                _ => "Выжидает"
            };
        }


        private static string NutName(NutKind kind)
        {
            return kind == NutKind.Walnut ? "Грецкий орех" : "Пекан";
        }
    }
}
