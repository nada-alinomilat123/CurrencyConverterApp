 using CurrencyConverterApp.Forms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private Button activeButton;
        private Color normalColor = Color.FromArgb(0, 0, 64);
        private Color activeColor = Color.FromArgb(0, 120, 215);


        private void button1_Click(object sender, EventArgs e)
        {


        }
        private bool isMenuOpen = true; 

        private void btnT_Click(object sender, EventArgs e)
        {
   
            isMenuOpen = !isMenuOpen;

            if (isMenuOpen)
            {
        
                pnlMenu.Width = 200;
                btnHome.Text = "الرئيسية";
                btnPrices.Text = "أسعار العملات";
                btnConvert.Text = "تحويل العملات";
                btnFavorites.Text = "المفضلة";
                btnHistory.Text = "التحليل التاريخي";
                btnLogout.Text = "تسجيل الخروج";

            }
            else
            {
            
                pnlMenu.Width = 60;
                btnHome.Text = "";
                btnPrices.Text = "";
                btnConvert.Text = "";
                btnFavorites.Text = "";
                btnHistory.Text = "";
                btnLogout.Text = "";

            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            btnHome_Click(this, EventArgs.Empty);
        }

        private void btnPrice_Click(object sender, EventArgs e)
        {
            PriceForm PriceForm = new PriceForm();
            SetActiveButton(btnPrices);

            ShowForm(PriceForm);
        }
       public void ShowForm(Form form)
        {
    
            pnlContent.Controls.Clear();

    
            form.TopLevel = false;

  
            form.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(form);
            form.Show();
        }
        public void SetActiveButton(Button clicked)
        {
            if (activeButton != null)
                activeButton.BackColor = normalColor;

            clicked.BackColor = activeColor;
            activeButton = clicked;
        }
        private void btnHome_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnHome);
            HomeForm HomeForm = new HomeForm();

            ShowForm(HomeForm);

        } 

      

        private void btnFavorites_Click(object sender, EventArgs e)
        {

            SetActiveButton(btnFavorites);
            FavoritesForm FavoritesForm = new FavoritesForm();

         
            ShowForm(FavoritesForm);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnHistory);
            HistoryForm HistoryForm = new HistoryForm();

            ShowForm(HistoryForm);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("هل تريدين تسجيل الخروج؟", "تأكيد", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                this.Hide();

                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() == DialogResult.OK)
                    {
                        this.Show();
                    }
                    else
                    {
                        Application.Exit();
                    }
                }
            }

        }

        private void btnConvert_Click_1(object sender, EventArgs e)
        {

            SetActiveButton(btnConvert);
            ConversionForm ConversionForm = new ConversionForm();

    
            ShowForm(ConversionForm);
        }
    }
}