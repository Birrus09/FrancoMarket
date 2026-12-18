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

        string usersPath;
        public Menu()
        {
            InitializeComponent();
            passwordBox.PasswordChar = '*';
            passwordInput.PasswordChar = '*';



            usersPath = Path.Combine(Directory.GetCurrentDirectory(), "resources", "Users");
            if (Directory.Exists(usersPath))
            {
                users = new DirectoryInfo(usersPath).GetDirectories().Select(directory => directory.Name).ToList();
            }
            /*string hi = " ";
            foreach (var item in users)
            {
                hi += $"{item}\n";
            }
            if(users.Count == 0)
            {
                hi = "empty";
            }
            MessageBox.Show(hi);*/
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

            if (input == "admin" && Hash.Encrypt256(passInput) == passWord)
            {
                onLogInAccept(input);
            }
            else
            {
                if (users.Contains(input))
                {
                    string path = Path.Combine(usersPath, input, "PWD.txt");
                    string pass = System.IO.File.ReadAllText(path);
                    if (Hash.Encrypt256(passInput) == pass)
                    {
                        onLogInAccept(input);
                    }
                    else
                    {
                        MessageBox.Show("Invalid credentials");
                        passwordInput.Text = "";
                        usernameInput.Text = "";
                    }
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
            if (Hash.Encrypt256(passwordBox.Text) == passWord)
            {
                onAdminAccept();
            }
            else
            {
                MessageBox.Show("incorrect password");
                passwordBox.Text = "";
            }
        }
        private void onLogInAccept(string input)
        {
            Modes mode = new Modes();
            mode.menu = this;
            mode.setName(input);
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
    }
}
