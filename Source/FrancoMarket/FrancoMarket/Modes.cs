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
    public partial class Modes : Form
    {
        public Menu menu;
        public string name;
        public Modes()
        {
            InitializeComponent();

            naame.Text = name;
        }

        private void Modes_FormClosed(object sender, FormClosedEventArgs e)
        {
            menu.Show();
        }
    }
}
