
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter
{
    public partial class ConverterForm : Form
    {
        private CurrencyRateService rateService;

        public ConverterForm()
        {
            InitializeComponent();
        }

        private List<Tuple<string, string>> favorites;

        public ConverterForm(
            CurrencyRateService service,
            List<Tuple<string, string>> favoriteList)
        {
            InitializeComponent();

            rateService = service;
            favorites = favoriteList;

            LoadCurrencies();
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            object temp = cmbFromCurrency.SelectedItem;

            cmbFromCurrency.SelectedItem = cmbToCurrency.SelectedItem;
            cmbToCurrency.SelectedItem = temp;

            btnConvert.PerformClick();
        }


        private void LoadCurrencies()
        {
            var archive = rateService.GetRatesArchive();

            if (archive.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات أسعار.");
                return;
            }

            DateTime latestDate = archive.Keys.Last();
            var rates = archive[latestDate].Rates;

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

            var currencies = rates.Keys
                .OrderBy(code => code)
                .Select(code => new KeyValuePair<string, string>(
                    code,
                    currencyNames.ContainsKey(code)
                        ? currencyNames[code]
                        : code))
                .ToList();

            cmbFromCurrency.DataSource = currencies.ToList();
            cmbFromCurrency.DisplayMember = "Value";
            cmbFromCurrency.ValueMember = "Key";

            cmbToCurrency.DataSource = currencies.ToList();
            cmbToCurrency.DisplayMember = "Value";
            cmbToCurrency.ValueMember = "Key";

            cmbFromCurrency.SelectedValue = "USD";
            cmbToCurrency.SelectedValue = "ILS";

            lblLatestDate.Text = "آخر تحديث للأسعار: " +
                latestDate.ToString("dd-MM-yyyy");
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            decimal amount;

            if (!decimal.TryParse(txtAmount.Text, out amount) || amount < 0)
            {
                MessageBox.Show("يرجى إدخال مبلغ صحيح وأكبر من أو يساوي صفر.");
                txtAmount.Focus();
                return;
            }

            if (cmbFromCurrency.SelectedValue == null ||
                cmbToCurrency.SelectedValue == null)
            {
                MessageBox.Show("يرجى اختيار العملتين.");
                return;
            }

            string fromCurrency = cmbFromCurrency.SelectedValue.ToString();
            string toCurrency = cmbToCurrency.SelectedValue.ToString();

            decimal result = rateService.ConvertCurrency(
    amount, fromCurrency, toCurrency);

            decimal unitRate = rateService.ConvertCurrency(
                1, fromCurrency, toCurrency);

            txtResult.Text = result.ToString("N4");

            lblExchangeRate.Text =
                "سعر الصرف: 1 " + fromCurrency +
                " = " + unitRate.ToString("N4") +
                " " + toCurrency;
        }

        private void lblLatestDate_Click(object sender, EventArgs e)
        {
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFromCurrency.SelectedValue == null ||
    cmbToCurrency.SelectedValue == null)
            {
                MessageBox.Show("يرجى اختيار العملتين.");
                return;
            }

            string fromCurrency = cmbFromCurrency.SelectedValue.ToString();
            string toCurrency = cmbToCurrency.SelectedValue.ToString();

            bool exists = favorites.Any(f =>
                f.Item1 == fromCurrency && f.Item2 == toCurrency);

            if (exists)
            {
                MessageBox.Show("هذه العملة موجودة بالفعل في المفضلة.");
                return;
            }


            favorites.Add(Tuple.Create(fromCurrency, toCurrency));

            MessageBox.Show("تمت إضافة العملات إلى المفضلة بنجاح.");
        }

        public void SetFavoriteCurrencies(string fromCurrency, string toCurrency)
        {
            cmbFromCurrency.SelectedValue = fromCurrency;
            cmbToCurrency.SelectedValue = toCurrency;
        }
      
    }
}

