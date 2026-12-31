using CurrencyConverterApp;
using CurrencyConverterApp.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public partial class FavoritesForm : Form
    {
        public FavoritesForm()
        {
            InitializeComponent();
        }

        private void FavoritesForm_Load(object sender, EventArgs e)
        {
            dgvFavorites.Rows.Clear();
            foreach (var pair in Favorites.All)
            {
                dgvFavorites.Rows.Add(pair.From, pair.To);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show("اختاري زوجاً من الجدول أولاً");
                return;
            }

            string from = dgvFavorites.CurrentRow.Cells[0].Value.ToString();
            string to = dgvFavorites.CurrentRow.Cells[1].Value.ToString();

            Favorites.Remove(from, to);
            FavoritesForm_Load(this, EventArgs.Empty);
        }

        private void btnUse_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show("اختاري زوجاً من الجدول أولاً");
                return;
            }

            string from = dgvFavorites.CurrentRow.Cells[0].Value.ToString();
            string to = dgvFavorites.CurrentRow.Cells[1].Value.ToString();

            MainForm main = (MainForm)this.ParentForm;

            ConversionForm conversion = new ConversionForm();
            conversion.PendingFrom = from;
            conversion.PendingTo =to;

            main.SetActiveButton(main.btnConvert);
            main.ShowForm(conversion);
        }

        private void dgvFavorites_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnUse_Click(sender,e);
        }

       
    }
}
