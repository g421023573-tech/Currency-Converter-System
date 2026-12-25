
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter
{
    public partial class FavoritesForm : Form
    {
        private CurrencyRateService rateService;
        private List<Tuple<string, string>> favorites;

        public FavoritesForm(
            CurrencyRateService service,
            List<Tuple<string, string>> favoriteList)
        {
            InitializeComponent();

            rateService = service;
            favorites = favoriteList;

           

            SetupFavoritesGrid();
            LoadFavorites();

            dgvFavorites.CellDoubleClick += dgvFavorites_CellDoubleClick;
        }


        private void SetupFavoritesGrid()
        {
            dgvFavorites.Columns.Clear();

            dgvFavorites.AutoGenerateColumns = false;

            dgvFavorites.Columns.Add("FromCurrency", "من العملة");
            dgvFavorites.Columns.Add("ToCurrency", "إلى العملة");

            dgvFavorites.Columns["FromCurrency"].DataPropertyName = "Item1";
            dgvFavorites.Columns["ToCurrency"].DataPropertyName = "Item2";

            dgvFavorites.AllowUserToAddRows = false;
            dgvFavorites.ReadOnly = true;

            dgvFavorites.Columns["FromCurrency"].Visible = true;
            dgvFavorites.Columns["ToCurrency"].Visible = true;

            dgvFavorites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFavorites.ColumnHeadersVisible = true;
            dgvFavorites.RowHeadersVisible = false;

            dgvFavorites.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            dgvFavorites.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            dgvFavorites.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            dgvFavorites.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
            dgvFavorites.EnableHeadersVisualStyles = false;
            dgvFavorites.Visible = true;
            dgvFavorites.BringToFront();

            dgvFavorites.Location = new System.Drawing.Point(40, 130);
            dgvFavorites.Size = new System.Drawing.Size(800, 400);

            dgvFavorites.BackgroundColor = System.Drawing.Color.LightGray;
            dgvFavorites.BorderStyle = BorderStyle.Fixed3D;
            dgvFavorites.GridColor = System.Drawing.Color.Black;

            dgvFavorites.ColumnHeadersVisible = true;
            dgvFavorites.RowHeadersVisible = false;
            dgvFavorites.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadFavorites()
        {
            dgvFavorites.Rows.Clear();

            foreach (var favorite in favorites)
            {
                dgvFavorites.Rows.Add(
                    favorite.Item1,
                    favorite.Item2
                );
            }

        }

        private void btnDeleteFavorite_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار زوج العملات المراد حذفه.");
                return;
            }

            int rowIndex = dgvFavorites.CurrentRow.Index;

            if (rowIndex >= 0 && rowIndex < favorites.Count)
            {
                favorites.RemoveAt(rowIndex);

                LoadFavorites();

                MessageBox.Show("تم حذف زوج العملات من المفضلة بنجاح.");
            }
        }

        private void btnUseFavorite_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار زوج العملات أولاً.");
                return;
            }

            int rowIndex = dgvFavorites.CurrentRow.Index;

            if (rowIndex < 0 || rowIndex >= favorites.Count)
            {
                return;
            }

            string fromCurrency = favorites[rowIndex].Item1;
            string toCurrency = favorites[rowIndex].Item2;

            ConverterForm converterForm = new ConverterForm(rateService, favorites);

            converterForm.SetFavoriteCurrencies(fromCurrency, toCurrency);

            converterForm.TopLevel = false;
            converterForm.FormBorderStyle = FormBorderStyle.None;
            converterForm.Dock = DockStyle.Fill;

            Control contentPanel = this.Parent;

            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(converterForm);

            converterForm.Show();

            
        }
        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            dgvFavorites.CurrentCell = dgvFavorites.Rows[e.RowIndex].Cells[0];

            btnUseFavorite_Click(sender, EventArgs.Empty);
        }
    }
}

