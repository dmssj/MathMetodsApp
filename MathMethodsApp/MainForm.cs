using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MathMethodsApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

        }

        private void calculateMenu_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBoxA.Text, out double a) ||
                !double.TryParse(textBoxB.Text, out double b) ||
                !double.TryParse(textBoxE.Text, out double epsi) ||
                a >= b || epsi <= 0)
            {
                MessageBox.Show("Некорректные входные данные");
                return;
            }

            string func = textBoxFunc.Text;
            if (string.IsNullOrWhiteSpace(func))
            {
                MessageBox.Show("Введите функцию f(x)");
                return;
            }

            Func<double, double> f;
            try
            {
                f = x => ExpressionParser.Evaluate(func, x);
                f(a);
            }
            catch
            {
                MessageBox.Show("Ошибка в формуле");
                return;
            }


            double xmin = Dichotomy(f, a, b, epsi);

            DrawChart(f, a, b, xmin);
            MessageBox.Show($"Минимум найден: x = {xmin:F6}");
        }

        private void clearMenu_Click(object sender, EventArgs e)
        {
            textBoxA.Clear();
            textBoxB.Clear();
            textBoxE.Clear();
            textBoxFunc.Clear();
            chart.Series.Clear();
        }

        double Dichotomy(Func<double, double> f, double a, double b, double e)
        {
            double d = e / 2;
            while (Math.Abs(b - a) > e)
            {
                double x1 = (a + b - d) / 2;
                double x2 = (a + b + d) / 2;
                if (f(x1) < f(x2)) b = x2;
                else a = x1;
            }
            return (a + b) / 2;
        }

        double Evaluate(string expr, double x)
        {
            expr = expr.Replace("x", x.ToString(System.Globalization.CultureInfo.InvariantCulture));
            return Convert.ToDouble(new DataTable().Compute(expr, ""));
        }

        void DrawChart(Func<double, double> f, double a, double b, double xmin)
        {
            chart.Series.Clear();

            var s = new Series("f(x)");
            s.ChartType = SeriesChartType.Line;

            for (double x = a; x <= b; x += (b - a) / 200)
                s.Points.AddXY(x, f(x));

            var min = new Series("min");
            min.ChartType = SeriesChartType.Point;
            min.MarkerSize = 10;
            min.Color = Color.Red;
            min.Points.AddXY(xmin, f(xmin));

            chart.Series.Add(s);
            chart.Series.Add(min);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
