using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.IO;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter
{
    public partial class RatesForm : Form
    {
        private CurrencyRateService rateService;

        private BindingList<CurrencyRateRow> currencyRows =
            new BindingList<CurrencyRateRow>();

        public RatesForm(CurrencyRateService service)
        {
            InitializeComponent();

            colCode.Visible = true;
            colCurrency.Visible = true;
            colRate.Visible = true;

            rateService = service;

            LoadDates();
        }

        private void LoadDates()
        {
            cmbDates.DataSource = null;

            var dates = rateService.GetRatesArchive()
                .Keys
                .OrderByDescending(date => date)
                .ToList();

            cmbDates.DataSource = dates;
            cmbDates.FormatString = "dd-MM-yyyy";
            cmbDates.FormattingEnabled = true;
        }
        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDates.SelectedItem != null)
            {
                DateTime selectedDate = (DateTime)cmbDates.SelectedItem;
                LoadRates(selectedDate);
            }
        }
        private void LoadRates(DateTime selectedDate)
        {
            currencyRows.Clear();

            var archive = rateService.GetRatesArchive();

            if (!archive.ContainsKey(selectedDate))
            {
                MessageBox.Show("لا توجد بيانات أسعار لهذا التاريخ.");
                return;
            }

            var data = archive[selectedDate];

            var currencyNames = new Dictionary<string, string>
    {
        { "USD", "الدولار الأمريكي" },
        { "ILS", "الشيكل الإسرائيلي" },
        { "JOD", "الدينار الأردني" },
        { "EGP", "الجنيه المصري" },
        { "SAR", "الريال السعودي" },
        { "AED", "الدرهم الإماراتي" },
        { "KWD", "الدينار الكويتي" },
        { "QAR", "الريال القطري" },
        { "BHD", "الدينار البحريني" },
        { "OMR", "الريال العماني" },
        { "TRY", "الليرة التركية" }
    };

            foreach (var rate in data.Rates)
            {
                currencyRows.Add(new CurrencyRateRow
                {
                    Code = rate.Key,
                    Currency = currencyNames.ContainsKey(rate.Key)
                        ? currencyNames[rate.Key]
                        : rate.Key,
                    Rate = rate.Value
                });
            }
            dgvRates.AutoGenerateColumns = false;
            dgvRates.DataSource = currencyRows;
          

            lblCurrencyCount.Text = "عدد العملات: " + currencyRows.Count;
            lblDataDate.Text = "تاريخ البيانات: " +
                selectedDate.ToString("dd-MM-yyyy");
        }

        private void btnRates_Click(object sender, EventArgs e)
        {

        }

        private void btnImportJson_Click(object sender, EventArgs e)
        {

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "اختيار ملفات JSON";
                openFileDialog.Filter = "JSON Files (*.json)|*.json";
                openFileDialog.Multiselect = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    int successCount = 0;

                    foreach (string file in openFileDialog.FileNames)
                    {
                        try
                        {
                            rateService.LoadJsonFile(file);
                            successCount++;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                "تعذر استيراد الملف:\n" + file +
                                "\nالسبب: " + ex.Message);
                        }
                    }

                    LoadDates();

                    MessageBox.Show(
                        "تم استيراد " + successCount + " ملف بنجاح.");
                }
            }

        }
    }
}