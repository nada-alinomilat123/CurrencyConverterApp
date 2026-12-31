using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace CurrencyConverterApp.Forms
{
    public partial class PriceForm : Form
    {  
        private readonly Dictionary<string, string> currencyNames = new Dictionary<string, string>
{
    { "USD", "دولار أمريكي" },
    { "EUR", "يورو" },
    { "GBP", "جنيه إسترليني" },
    { "JPY", "ين ياباني" },
    { "JOD", "دينار أردني" },
    { "SAR", "ريال سعودي" },
    { "AED", "درهم إماراتي" },
    { "EGP", "جنيه مصري" },
    { "ILS", "شيكل" },
    { "KWD", "دينار كويتي" },
    { "CHF", "فرنك سويسري" },
    { "CAD", "دولار كندي" },
    { "QAR", "ريال قطري" },
 { "BHD", "دينار بحريني" },
 { "OMR", "ريال عماني" },
 { "TRY", "ليرة تركية" }

};
        public PriceForm()
               {
            InitializeComponent();
        }

        private void dgvRates_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void PriceForm_Load(object sender, EventArgs e)
        {


        }

        private void lblPrice_Click(object sender, EventArgs e)
        {

        }

        private void btnImport_Click(object sender, EventArgs e)
        {

         
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "ملفات JSON|*.json";
            dialog.Multiselect = true;

 
            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

          

            int successCount = 0;
            var failedFiles = new List<string>();

            foreach (string file in dialog.FileNames)
            {
           
                string fileName = Path.GetFileName(file);

                try
                {
                    DailyRates day = CurrencyRateLoader.Load(file);
                    AppData.Archive.AddDay(day);
                    successCount++;
                }
                catch (Exception ex)
                {
                    failedFiles.Add(fileName);

                    MessageBox.Show(
                        $"فشل استيراد الملف: {fileName}\n{ex.Message}",
                        "خطأ في الاستيراد",
                        MessageBoxButtons.OK,

                        MessageBoxIcon.Error);
                   

                }
            }

         
            MessageBox.Show(
                $"تم استيراد {successCount} من أصل {dialog.FileNames.Length} ملف.",
                "انتهى الاستيراد",
                MessageBoxButtons.OK,
                failedFiles.Count == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
             cmbDates .Items. Clear();
            lblMessage.Text = $"تم تحديث الأسعار بنجاح";
            foreach (DateTime date in AppData.Archive.Days.Keys)
            {
                cmbDates.Items.Add(date.ToString("dd-MM-yyyy"));
            }
        }


        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDates.SelectedItem == null)
                return;

            dgvRates.Rows.Clear();

            string selected = cmbDates.SelectedItem.ToString();
            DateTime date = DateTime.ParseExact(selected, "dd-MM-yyyy", CultureInfo.InvariantCulture);
            if (!AppData.Archive.Days.ContainsKey(date))
            {
                lblMessage.Text = "لاتوجدبيانات لهذا التاريخ";
                return;
            }
            lblMessage.Text = "";
         
            DailyRates day = AppData.Archive.Days[date];

            foreach (var item in day.Rates)
            {
     
                string name;
                if (!currencyNames.TryGetValue(item.Key, out name))
                    name = "";

                dgvRates.Rows.Add(item.Key, name, item.Value.ToString("F4"));
            }

    
            lblCount.Text = "عدد العملات: " + day.Rates.Count;
        }

        

       
    }
    }

   
    