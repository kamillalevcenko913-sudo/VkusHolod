using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SatisfactionApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //ВОЙТИ КАК ГОСТЬ
        private void btnGuest_Click(object sender, EventArgs e)
        {
            GuestForm guest = new GuestForm();
            guest.Show();
            this.Hide();
        }
        //ВОЙТИ КАК АДМИНИСТРАТОР
        private void btnAdmin_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Cream777") //пароль!!!!!!!ю
            {
                AdminForm admin = new AdminForm();
                admin.Show();
                this.Hide();
            }
            else
            {
                lblError.Text = "Неверный пароль!";
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
