using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using KnnLab.Core;

namespace KnnLab.App
{
    public class NeighborPlot : Canvas
    {
        private const int LeftEdge = 44;
        private const int Bottom = 400;
        private const int Side = 368;
        private bool combatMode;
        private readonly Ellipse selection = new Ellipse
        {
            Width = 30, Height = 30, Stroke = Brushes.RoyalBlue, StrokeThickness = 2
        };

        private Axes axes = Axes.Nuts;
        private double Scale => (double)Side / axes.Range;


        public void SetAxes(bool combat)
        {
            combatMode = combat;
            axes = combat ? Axes.Combat : Axes.Nuts;
        }


        public void Draw<T>(SearchResult<T> result, Point coordinates, SearchReplay replay) where T : Sample
        {
            Children.Clear();
            DrawGrid(combatMode);

            Point query = Position(coordinates.X, coordinates.Y);
            if (replay.ShowNeighbors && result.Neighbors.Count > 0)
            {
                DrawNeighbors(result.Neighbors, query);
            }

            if (replay.CurrentIndex >= 0)
            {
                Sample current = result.InputOrder[replay.CurrentIndex].Sample;
                Point point = Position(current.X, current.Y);
                DrawLine(query.X, query.Y, point.X, query.Y, Brushes.DarkOrange);
                DrawLine(point.X, query.Y, point.X, point.Y, Brushes.DarkOrange);
                DrawLine(query.X, query.Y, point.X, point.Y, Brushes.DarkSlateGray);
            }

            for (int i = 0; i < result.Ranked.Count; i++)
            {
                Sample sample = result.Ranked[i].Sample;
                Point point = Position(sample.X, sample.Y);
                int rank = replay.ShowNeighbors && i < result.Neighbors.Count ? i + 1 : 0;
                DrawSample(sample, point, rank, query);
            }

            if (replay.CurrentIndex >= 0)
            {
                Highlight(result.InputOrder[replay.CurrentIndex].Sample);
            }

            Rectangle diamond = new Rectangle
            {
                Width = 12, Height = 12, Fill = Brushes.Black, Stroke = Brushes.White,
                RenderTransform = new RotateTransform(45, 6, 6)
            };
            Place(diamond, query.X - 6, query.Y - 6);
        }


        private void DrawNeighbors<T>(IReadOnlyList<Neighbor<T>> neighbors, Point query) where T : Sample
        {
            double radius = neighbors[^1].Distance * Scale;
            Ellipse circle = new Ellipse
            {
                Width = 2 * radius,
                Height = 2 * radius,
                Stroke = Brushes.SlateGray,
                StrokeDashArray = new DoubleCollection { 5, 4 },
                Fill = new SolidColorBrush(Color.FromArgb(18, 30, 120, 110))
            };
            circle.Clip = new RectangleGeometry(new Rect(LeftEdge - query.X + radius,
                Bottom - Side - query.Y + radius, Side, Side));
            Place(circle, query.X - radius, query.Y - radius);

            foreach (Neighbor<T> item in neighbors)
            {
                Point point = Position(item.Sample.X, item.Sample.Y);
                DrawLine(query.X, query.Y, point.X, point.Y, Brushes.SlateGray);
            }
        }


        public void SelectPoint(Sample? sample)
        {
            Children.Remove(selection);
            if (sample != null)
            {
                Point point = Position(sample.X, sample.Y);
                Place(selection, point.X - 15, point.Y - 15);
            }
        }


        private void Highlight(Sample sample)
        {
            Point point = Position(sample.X, sample.Y);
            Ellipse ring = new Ellipse { Width = 25, Height = 25, Stroke = Brushes.DarkOrange, StrokeThickness = 2 };
            Place(ring, point.X - 12.5, point.Y - 12.5);
        }


        private void DrawSample(Sample sample, Point point, int rank, Point query)
        {
            Brush color = sample switch
            {
                Nut nut => nut.Kind == NutKind.Walnut ? Brushes.Teal : Brushes.SaddleBrown,
                Encounter item => Combat.Decide(item.Aggression) switch
                {
                    Behavior.Flee => Brushes.SteelBlue,
                    Behavior.Attack => Brushes.Firebrick,
                    _ => Brushes.DarkGoldenrod
                },
                _ => throw new ArgumentException("Неизвестный тип точки.")
            };

            bool square = sample is Nut { Kind: NutKind.Pecan };
            double size = rank == 0 ? 13 : 18;
            Shape mark = square ? new Rectangle() : new Ellipse();
            mark.Fill = color;
            mark.Width = mark.Height = size;
            Place(mark, point.X - size / 2, point.Y - size / 2);

            string label = rank == 0 ? sample.Id : rank + "·" + sample.Id;
            TextBlock caption = new TextBlock { Text = label, FontSize = 13, Background = Brushes.White };
            caption.Measure(new Size(60, 25));
            double x = point.X + 16;
            double y = point.Y - 9;
            Rect bounds = new Rect(x, y, caption.DesiredSize.Width, caption.DesiredSize.Height);
            bounds.Inflate(9, 9);
            if (x + caption.DesiredSize.Width > Width || bounds.Contains(query))
            {
                x = point.X - caption.DesiredSize.Width / 2;
                y = point.Y > Bottom - 35 ? point.Y - 31 : point.Y + 12;
            }

            Place(caption, x, y);
        }


        public Point ReadPoint(Point point)
        {
            double x = axes.MinX + Math.Round((point.X - LeftEdge) / Scale);
            double y = axes.MinY + Math.Round((Bottom - point.Y) / Scale);
            return new Point(x, y);
        }


        public Point Limit(Point point)
        {
            return new Point(Math.Clamp(point.X, axes.MinX, axes.MinX + axes.Range),
                             Math.Clamp(point.Y, axes.MinY, axes.MinY + axes.Range));
        }


        private Point Position(double x, double y)
        {
            return new Point(LeftEdge + (x - axes.MinX) * Scale, Bottom - (y - axes.MinY) * Scale);
        }


        private void DrawGrid(bool combat)
        {
            int step = combat ? 10 : 2;
            for (int i = 0; i <= axes.Range; i += step)
            {
                double x = LeftEdge + i * Scale;
                double y = Bottom - i * Scale;
                Brush stroke = i == 0 ? Brushes.SlateGray : Brushes.Gainsboro;
                DrawLine(x, Bottom, x, Bottom - Side, stroke);
                DrawLine(LeftEdge, y, LeftEdge + Side, y, stroke);
                LabelPoint((axes.MinX + i).ToString(), x - 9, Bottom + 3);
                LabelPoint((axes.MinY + i).ToString(), LeftEdge - 32, y - 10);
            }

            LabelPoint(combat ? "Дистанция (Distance), м" : "Ширина, мм", LeftEdge, 1);
            LabelPoint(combat ? "Здоровье (HP), %" : "Длина, мм", LeftEdge + Side - (combat ? 124 : 75), Bottom + 21);
        }


        private void DrawLine(double x1, double y1, double x2, double y2, Brush stroke)
        {
            Children.Add(new Line { X1 = x1, Y1 = y1, X2 = x2, Y2 = y2, Stroke = stroke });
        }


        private void LabelPoint(string caption, double x, double y)
        {
            TextBlock label = new TextBlock { Text = caption, Background = Brushes.White };
            Place(label, x, y);
        }


        private void Place(UIElement element, double x, double y)
        {
            SetLeft(element, x);
            SetTop(element, y);
            Children.Add(element);
        }
    }
}
