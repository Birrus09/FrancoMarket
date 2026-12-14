using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FrancoMarket
{
    public partial class Menu : Form
    {
        bool adminEn = false;
        string passWord = "AlfivescovoBerg";
        public Menu()
        {
            InitializeComponent();
        }

        private void adminButton_Click(object sender, EventArgs e)
        {
            adminEn = !adminEn;
            adminPanel.Visible = adminEn;
        }

        private void access_Click(object sender, EventArgs e)
        {
            if (passwordBox.Text == passWord)
            {
                onAdminAccept();
            }
            else
            {
                MessageBox.Show("Incorrect Password");
                passwordBox.Text = "";
            }
        }
        private void onAdminAccept()
        {
            Admin admin = new Admin();
            admin.menu = this;
            admin.Show();
            this.Hide();
        }
    }
}
