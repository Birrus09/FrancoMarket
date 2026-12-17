using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FrancoMarket
{
    public partial class Menu : Form
    {
        bool adminEn = false;
        bool loginEn = false;
        string passWord = "121841172071319816311418751232150107230017121022820352291092021191891421701822020132250";
        List<string> users = new List<string>();
        public Menu()
        {
            InitializeComponent();
            passwordBox.PasswordChar = '*';
            passwordInput.PasswordChar = '*';

            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "resources", "names.json");
            string son = File.ReadAllText(filePath);
            users = JsonSerializer.Deserialize<List<string>>(son);
        }

        private void adminButton_Click(object sender, EventArgs e)
        {
            adminEn = !adminEn;
            loginEn = false;
            adminPanel.Visible = adminEn;
            loginPanel.Visible = false;
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            loginEn = !loginEn;
            adminEn = false;
            loginPanel.Visible = loginEn;
            adminPanel.Visible = false;
        }

        private void login_Click(object sender, EventArgs e)
        {
            string input = usernameInput.Text;
            string passInput = passwordInput.Text;

            if (input == "admin" && Hash(passInput) == passWord)
            {
                onLogInAccept();
            }
            else
            {
                if (users.Contains(input))
                {
                    onLogInAccept();
                }
                else
                {
                    MessageBox.Show("Invalid credentials");
                    passwordInput.Text = "";
                    usernameInput.Text = "";
                }
            }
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
        private void onLogInAccept()
        {
            Modes mode = new Modes();
            mode.menu = this;
            mode.Show();
            this.Hide();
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
