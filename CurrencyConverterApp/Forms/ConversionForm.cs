using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class ConversionForm : Form
    {
        public string PendingFrom;
        public string PendingTo;
        public ConversionForm()
        {
            InitializeComponent();

            Load += ConversionForm_Load;
            btnSwap.Click += btnSwap_Click;
            btnConvert.Click += btnConvert_Click;
            btnAddFavorite.Click += btnAddFavorite_Click;
            txtAmount.TextChanged += (s, e) => Recalculate(false);
            cmbFrom.SelectedIndexChanged += (s, e) => Recalculate(false);
            cmbTo.SelectedIndexChanged += (s, e) => Recalculate(false);
        }

        private void ConversionForm_Load(object sender, EventArgs e)
        {
            if (PendingFrom != null) cmbFrom.SelectedItem = PendingFrom;
            if (PendingTo != null) cmbTo.SelectedItem = PendingTo;

            var latest = AppData.Archive.Latest;
            if (latest == null)
            {
                lblDate.Text = "لا توجد أسعار محملة";
                btnConvert.Enabled = false;
                return;
            }

            string[] codes = latest.Rates.Keys.OrderBy(c => c).ToArray();
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();
            cmbFrom.Items.AddRange(codes);
            cmbTo.Items.AddRange(codes);

            cmbFrom.SelectedItem = "USD";
            cmbTo.SelectedItem = "ILS";

            lblDate.Text = "أحدث تاريخ للأسعار: " + latest.Date;
            Recalculate(false);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            Recalculate(true);
            MessageBox.Show("تم تحويل بنجاح");
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            int temp = cmbFrom.SelectedIndex;
            cmbFrom.SelectedIndex = cmbTo.SelectedIndex;
            cmbTo.SelectedIndex = temp;
            Recalculate(false);
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            bool added = Favorites.Add(from, to);
            MessageBox.Show(added
                ? "تمت إضافة الزوج إلى المفضلة"
                : "هذا الزوج موجود في المفضلة مسبقاً");
        }

    
        private void Recalculate(bool showErrors)
        {
            var latest = AppData.Archive.Latest;
            if (latest == null || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
                return;

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            if (!decimal.TryParse(txtAmount.Text, NumberStyles.Number,
                                  CultureInfo.InvariantCulture, out decimal amount) || amount < 0)
            {
                txtResult.Text = "";
                if (showErrors)
                    MessageBox.Show("أدخل مبلغاً رقمياً صحيحاً وغير سالب");
                return;
            }

            if (!latest.Rates.TryGetValue(from, out decimal rateFrom) ||
                !latest.Rates.TryGetValue(to, out decimal rateTo))
            {
                txtResult.Text = "";
                if (showErrors)
                    MessageBox.Show("العملة غير متوفرة في أحدث الأسعار");
                return;
            }

            decimal result = amount * (rateTo / rateFrom);
            txtResult.Text = result.ToString("N4", CultureInfo.InvariantCulture);

            decimal unitRate = rateTo / rateFrom;
            lblRate.Text = $"1 {from} = {unitRate.ToString("N6", CultureInfo.InvariantCulture)} {to}";
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}