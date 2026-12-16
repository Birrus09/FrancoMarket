using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.IO;

namespace FrancoMarket
{
    public partial class Menu : Form
    {
        bool adminEn = false;
        string passWord = "121841172071319816311418751232150107230017121022820352291092021191891421701822020132250";
        public Menu()
        {
            InitializeComponent();
            passwordBox.PasswordChar = '*';
        }

        private void adminButton_Click(object sender, EventArgs e)
        {
            adminEn = !adminEn;
            adminPanel.Visible = adminEn;
        }

        private void access_Click(object sender, EventArgs e)
        {
            if (Hash(passwordBox.Text) == passWord)
            {
                onAdminAccept();
            }
            else
            {
                MessageBox.Show("incorrect password");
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

        private static string Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = sha256.ComputeHash(bytes);
                StringBuilder builder = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    builder.Append(b.ToString());
                }
                return builder.ToString();
            }
        }
    }
}
