using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverterApp
{
    public partial class HistoryForm : Form
    {
        public HistoryForm()
        {
            InitializeComponent();
        }

        private void HistoryForm_Load(object sender, EventArgs e)
        {
            var latest = AppData.Archive.Latest;

            if (latest == null)
            {
                lblCount.Text = "لا توجد بيانات محملة";
                btnAnalyze.Enabled = false;
                return;
            }

            cmbCurrency.Items.Clear();

            foreach (string code in latest.Rates.Keys.OrderBy(c => c))
            {
                if (code != "USD")
                {
                    cmbCurrency.Items.Add(code);
                }
            }

            if (cmbCurrency.Items.Count > 0)
            {
                cmbCurrency.SelectedIndex = 0;
            }
        }

        private void btnAnalyze_Click(object sender, EventArgs e)

        {
    
            if (!DateTime.TryParseExact(txtFrom.Text, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fromDate)
    || !DateTime.TryParseExact(txtTo.Text, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime toDate))
            {
                MessageBox.Show("أدخلي التاريخ بصيغة dd-MM-yyyy");
                return;
            }

            if (fromDate > toDate)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");
                return;
            }

            string currency = cmbCurrency.SelectedItem.ToString();
            var values = new List<decimal>();
            var dates = new List<DateTime>();

            foreach (var day in AppData.Archive.Days)
            {
                if (day.Key >= fromDate && day.Key <= toDate && day.Value.Rates.ContainsKey(currency))
                {
                    values.Add(day.Value.Rates[currency]);
                    dates.Add(day.Key);
                }
            }

            if (values.Count == 0)
            {
                lblCount.Text = "لا توجد بيانات لهذه الفترة";
                chartRates.Series.Clear();
                return;
            }
            lblCount.Text = "عدد الأيام: " + values.Count;
lblMin.Text = "أدنى: " + values.Min().ToString("N4", CultureInfo.InvariantCulture);
lblMax.Text = "أعلى: " + values.Max().ToString("N4", CultureInfo.InvariantCulture);
lblAvg.Text = "المتوسط: " + values.Average().ToString("N4", CultureInfo.InvariantCulture);

chartRates.Series.Clear();
var series = chartRates.Series.Add("سعر " + currency);
series.ChartType = SeriesChartType.Line;

for (int i = 0; i < values.Count; i++)
{
    series.Points.AddXY(dates[i].ToString("dd-MM"), values[i]);
}
        }

        private void txtDate_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
