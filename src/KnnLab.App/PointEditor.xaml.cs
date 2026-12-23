using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using KnnLab.Core;

namespace KnnLab.App
{
    public partial class PointEditor : Window
    {
        private readonly Axes axes;
        public Sample Value { get; private set; }


        public PointEditor(Sample sample, bool adding)
        {
            InitializeComponent();
            Value = sample;
            Title = (adding ? "Добавить точку " : "Изменить точку ") + sample.Id;
            XInput.Text = sample.X.ToString();
            YInput.Text = sample.Y.ToString();
            XInput.SelectAll();

            if (sample is Nut nut)
            {
                axes = Axes.Nuts;
                XLabel.Content = "Длина, мм (24–40)";
                YLabel.Content = "Ширина, мм (16–32)";
                NutType.SelectedIndex = nut.Kind == NutKind.Walnut ? 0 : 1;
                CombatFields.Visibility = Visibility.Collapsed;
            }
            else
            {
                axes = Axes.Combat;
                XLabel.Content = "Здоровье противника, % (0–100)";
                YLabel.Content = "Дистанция до игрока, м (0–100)";
                AggressionInput.Text = ((Encounter)sample).Aggression.ToString();
                NutFields.Visibility = Visibility.Collapsed;
            }
        }


        private void Save(object sender, RoutedEventArgs args)
        {
            if (!ReadCoordinate(XInput, axes.MinX, out double x) ||
                !ReadCoordinate(YInput, axes.MinY, out double y))
            {
                return;
            }

            if (Value is Nut)
            {
                NutKind kind = NutType.SelectedIndex == 0 ? NutKind.Walnut : NutKind.Pecan;
                Value = new Nut(Value.Id, x, y, kind);
            }
            else
            {
                if (!int.TryParse(AggressionInput.Text, out int aggression) || aggression < 0 || aggression > 100)
                {
                    ShowError(AggressionInput, "Введите целое число от 0 до 100.");
                    return;
                }

                Value = new Encounter(Value.Id, x, y, aggression);
            }

            DialogResult = true;
        }


        private bool ReadCoordinate(TextBox input, int minimum, out double value)
        {
            string text = input.Text.Trim().Replace(',', '.');
            int dot = text.IndexOf('.');
            if (!double.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value)
                || !double.IsFinite(value) || value < minimum || value > minimum + axes.Range
                || (dot >= 0 && text.Length - dot > 3))
            {
                ShowError(input, $"Введите число от {minimum} до {minimum + axes.Range}, до двух знаков после запятой.");
                return false;
            }

            return true;
        }


        private void ShowError(TextBox input, string message)
        {
            Error.Text = message;
            input.Focus();
            input.SelectAll();
        }
    }
}
