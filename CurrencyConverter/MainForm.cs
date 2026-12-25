using CurrencyConverter;
using CurrencyConverter.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class MainForm : Form
    {
        private CurrencyRateService rateService;
        private List<Control> homeControls;
        private List<Tuple<string, string>> favorites =
    new List<Tuple<string, string>>();
        public MainForm()
        {
            InitializeComponent();
            homeControls = pnlContent.Controls.Cast<Control>().ToList();

            rateService = new CurrencyRateService();
            rateService.LoadInitialData();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnToggleSidebar_Click(object sender, EventArgs e)
        {
            if (pnlSidebar.Width == 220)
            {
                pnlSidebar.Width = 70;
            }
            else
            {
                pnlSidebar.Width = 220;
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            foreach (Control control in homeControls)
            {
                pnlContent.Controls.Add(control);
                control.Visible = true;
            }
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            RatesForm ratesForm = new RatesForm(rateService);

            ratesForm.TopLevel = false;
            ratesForm.FormBorderStyle = FormBorderStyle.None;
            ratesForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(ratesForm);
            ratesForm.Show();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            HistoryForm historyForm = new HistoryForm(rateService);

            historyForm.TopLevel = false;
            historyForm.FormBorderStyle = FormBorderStyle.None;
            historyForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(historyForm);
            historyForm.Show();
        }


        private void btnconverter_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            ConverterForm converterForm = new ConverterForm(rateService, favorites);

            converterForm.TopLevel = false;
            converterForm.FormBorderStyle = FormBorderStyle.None;
            converterForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(converterForm);

            converterForm.Show();
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            FavoritesForm favoritesForm = new FavoritesForm(rateService, favorites);

            favoritesForm.TopLevel = false;
            favoritesForm.FormBorderStyle = FormBorderStyle.None;
            favoritesForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(favoritesForm);

            favoritesForm.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            favorites.Clear();
            pnlContent.Controls.Clear();
            this.Close();
        }
    }
       
        
}

