
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter
{
    public partial class HistoryForm : Form
    {
        private CurrencyRateService rateService;

        public HistoryForm()
        {
            InitializeComponent();
        }

        public HistoryForm(CurrencyRateService service)
        {
            InitializeComponent();

            rateService = service;

            btnAnalyze.Click += btnAnalyze_Click;

            LoadCurrencies();
            SetupChart();
        }

        private void LoadCurrencies()
        {
            cmbCurrency.Items.Clear();

            var archive = rateService.GetRatesArchive();

            if (archive.Count == 0)
                return;

            var currencies = archive.Values
                .SelectMany(data => data.Rates.Keys)
                .Distinct()
                .Where(code => code != "USD")
                .OrderBy(code => code)
                .ToList();

            foreach (string currency in currencies)
            {
                cmbCurrency.Items.Add(currency);
            }

            if (cmbCurrency.Items.Count > 0)
                cmbCurrency.SelectedIndex = 0;
        }

        private void SetupChart()
        {
            chartHistory.Series.Clear();
            chartHistory.ChartAreas.Clear();
            chartHistory.Legends.Clear();

            ChartArea area = new ChartArea("HistoryArea");

            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = "سعر العملة مقابل الدولار";
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -45;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;

            chartHistory.ChartAreas.Add(area);

            Series series = new Series("سعر العملة");

            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 3;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 8;
            series.XValueType = ChartValueType.String;
            series.YValueType = ChartValueType.Double;

            chartHistory.Series.Add(series);
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            if (rateService == null)
            {
                MessageBox.Show("لم يتم ربط خدمة أسعار العملات.");
                return;
            }

            if (cmbCurrency.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار العملة.");
                return;
            }

            DateTime fromDate = dtpFromDate.Value.Date;
            DateTime toDate = dtpToDate.Value.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية.");
                return;
            }

            string currency = cmbCurrency.SelectedItem.ToString();

            var archive = rateService.GetRatesArchive();

            var points = new List<Tuple<DateTime, decimal>>();

            foreach (var item in archive)
            {
                DateTime date = item.Key;
                CurrencyData data = item.Value;

                if (date >= fromDate &&
                    date <= toDate &&
                    data.Rates.ContainsKey(currency))
                {
                    points.Add(
                        Tuple.Create(date, data.Rates[currency])
                    );
                }
            }

            points = points.OrderBy(p => p.Item1).ToList();

            if (points.Count == 0)
            {
                chartHistory.Series[0].Points.Clear();

                lblDays.Text = "عدد الأيام: 0";
                lblMin.Text = "أقل سعر: -";
                lblMax.Text = "أعلى سعر: -";
                lblAverage.Text = "متوسط السعر: -";

                MessageBox.Show("لا توجد بيانات لهذه العملة خلال الفترة المحددة.");
                return;
            }

            Series series = chartHistory.Series[0];
            series.Points.Clear();

            foreach (var point in points)
            {
                int index = series.Points.AddXY(
                    point.Item1.ToString("dd-MM-yyyy"),
                    (double)point.Item2
                );

                series.Points[index].ToolTip =
                    point.Item1.ToString("dd-MM-yyyy") +
                    " : " + point.Item2.ToString("0.0000");
            }

            decimal minRate = points.Min(p => p.Item2);
            decimal maxRate = points.Max(p => p.Item2);
            decimal averageRate = points.Average(p => p.Item2);

            lblDays.Text = "عدد الأيام: " + points.Count;
            lblMin.Text = "أقل سعر: " + minRate.ToString("0.0000");
            lblMax.Text = "أعلى سعر: " + maxRate.ToString("0.0000");
            lblAverage.Text = "متوسط السعر: " +
                              averageRate.ToString("0.0000");
        }
    }
}

