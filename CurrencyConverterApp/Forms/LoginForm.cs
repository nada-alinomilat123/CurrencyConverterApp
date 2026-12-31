using CurrencyConverterApp.Models;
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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
       
        {
           
            User user = new User();
            user.Username = "Admin";
            user.Password = "123";

            if (user.Validate(txtUsername.Text, txtPassword.Text))
            {
              
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
             
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة ");
                txtPassword.Clear();
            }
        }

        
    }
    }

