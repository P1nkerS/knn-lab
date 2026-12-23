using System.Diagnostics;
using System.Globalization;
using System.Windows.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using KnnLab.Core;

namespace KnnLab.App
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        private SearchReplay replay = new SearchReplay(0);
        private Action? drawFrame;
        private readonly Stopwatch searchTime = new Stopwatch();
        private static readonly Point NutStart = new Point(32, 24);
        private static readonly Point CombatStart = new Point(90, 10);
        private Point nutQuery = NutStart;
        private Point combatQuery = CombatStart;
        private readonly SampleSet<Nut> nuts = new SampleSet<Nut>(Example.Nuts);
        private readonly SampleSet<Encounter> combatCases = new SampleSet<Encounter>(Example.Encounters);
        private Point QueryPoint => CombatTab.IsSelected ? combatQuery : nutQuery;


        public MainWindow()
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
            InitializeComponent();
            timer.Tick += (sender, args) => Advance();
            Closed += (sender, args) => timer.Stop();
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
            int count = combat ? combatCases.Points.Count : nuts.Points.Count;

            CountBox.SelectionChanged -= ChangeK;
            CountBox.ItemsSource = Enumerable.Range(1, count);
            CountBox.IsEnabled = count > 0;
            CountBox.SelectedItem = combat ? combatCases.K : nuts.K;
            CountBox.SelectionChanged += ChangeK;
            ShowResult();
        }


        private void ChangeK(object sender, SelectionChangedEventArgs args)
        {
            if (CombatTab.IsSelected)
            {
                combatCases.K = (int)CountBox.SelectedItem;
            }
            else
            {
                nuts.K = (int)CountBox.SelectedItem;
            }

            ShowResult();
        }


        private void Reset(object sender, RoutedEventArgs args)
        {
            if (CombatTab.IsSelected)
            {
                combatQuery = CombatStart;
                combatCases.Reset();
            }
            else
            {
                nutQuery = NutStart;
                nuts.Reset();
            }

            ShowMode();
        }


        private void SelectPoint(object sender, SelectionChangedEventArgs args)
        {
            Sample? point = Table.SelectedValue as Sample;
            EditButton.IsEnabled = DeleteButton.IsEnabled = point != null;
            if (point != null)
            {
                Pause();
            }

            Plot.SelectPoint(point);
        }


        private void AddPoint(object sender, RoutedEventArgs args)
        {
            Sample point = CombatTab.IsSelected
                ? new Encounter(combatCases.NextId(), combatQuery.X, combatQuery.Y, 50)
                : new Nut(nuts.NextId(), nutQuery.X, nutQuery.Y, NutKind.Walnut);
            OpenEditor(point, true);
        }


        private void EditPoint(object sender, RoutedEventArgs args)
        {
            if (Table.SelectedValue is Sample point)
            {
                OpenEditor(point, false);
            }
        }


        private void OpenEditor(Sample point, bool adding)
        {
            Pause();
            PointEditor editor = new PointEditor(point, adding) { Owner = this };
            if (editor.ShowDialog() != true)
            {
                return;
            }

            if (editor.Value is Nut nut)
            {
                nuts.Save(nut);
            }
            else
            {
                combatCases.Save((Encounter)editor.Value);
            }

            ShowMode();
            Table.SelectedValue = editor.Value;
            Table.ScrollIntoView(Table.SelectedItem);
        }


        private void DeletePoint(object sender, RoutedEventArgs args)
        {
            if (Table.SelectedValue is Nut nut)
            {
                nuts.Remove(nut.Id);
            }
            else if (Table.SelectedValue is Encounter item)
            {
                combatCases.Remove(item.Id);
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
            Pause();
            searchTime.Restart();
            if (CombatTab.IsSelected)
            {
                SearchResult<Encounter> result = Knn.Find(combatCases.Points, combatQuery.X, combatQuery.Y, combatCases.K);
                searchTime.Stop();
                Query.Text = $"HP {combatQuery.X} %     Дистанция {combatQuery.Y} м";
                if (Knn.PredictAggression(result) is double aggression)
                {
                    Aggression.Text = $"{aggression:0.##} %   {ActionName(Combat.Decide(aggression))}";
                    IEnumerable<int> values = result.Neighbors.Select(item => item.Sample.Aggression);
                    string sum = combatCases.K <= 5 ? "(" + string.Join(" + ", values) + ")" : values.Sum().ToString();
                    Average.Text = $"{sum} / {combatCases.K}";
                }

                PrepareReplay(result, item => item.Aggression + " %");
            }
            else
            {
                SearchResult<Nut> result = Knn.Find(nuts.Points, nutQuery.X, nutQuery.Y, nuts.K);
                searchTime.Stop();
                Query.Text = $"Орех {nutQuery.X} × {nutQuery.Y} мм";
                if (result.Neighbors.Count > 0)
                {
                    Vote vote = Knn.Classify(result);
                    Kind.Text = vote.Prediction is NutKind kind ? NutName(kind) : "Ничья";
                    Votes.Text = $"{vote.Walnuts} из {nuts.K}  ({(double)vote.Walnuts / nuts.K:0.#%})\n"
                               + $"{vote.Pecans} из {nuts.K}  ({(double)vote.Pecans / nuts.K:0.#%})";
                }

                PrepareReplay(result, item => NutName(item.Kind));
            }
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
