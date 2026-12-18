using merluzzi;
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
    public partial class Admin : Form
    {
        public Menu menu;

        string stampCode;
        string stampName;
        string stampCurrency;
        float stampValue;

        string codSprite;
        string codName;
        string codLength;
        string codOmega;
        string codWeight;
        float codHealth;

        CollezioneDev coll = new CollezioneDev();

        public Admin()
        {
            InitializeComponent();
        }

        private void Admin_FormClosed(object sender, FormClosedEventArgs e)
        {
            menu.Show();
        }

        private void Admin_Load(object sender, EventArgs e)
        {

        }

        private void stampCodeBox_TextChanged(object sender, EventArgs e)
        {
            stampCode = stampCodeBox.Text;
        }

        private void stampNameBox_TextChanged(object sender, EventArgs e)
        {
            stampName = stampNameBox.Text;
        }

        private void stampCurrencyBox_TextChanged(object sender, EventArgs e)
        {
            stampCurrency = stampCurrencyBox.Text;
        }

        private void stampValueBox_ValueChanged(object sender, EventArgs e)
        {
            stampValue = (float)stampValueBox.Value;
        }

        private void createStamp_Click(object sender, EventArgs e)
        {
            Francobollo f = new Francobollo(stampValue, stampName, stampCurrency, stampCode);
            coll.Francobolli.Add(f);

            coll.save(Path.Combine(Directory.GetCurrentDirectory(), "resources", "test.txt"));
        }

        private void createCod_Click(object sender, EventArgs e)
        {
            //wait until advanced cod creation (maxHealth, moves)
            //Merluzzo m = new Merluzzo(codName, codLength, codOmega, codWeight);
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        bool listEnabled = false;
        private void button1_Click(object sender, EventArgs e)
        {
            listEnabled = !listEnabled;
            skillBox.Visible = listEnabled;
        }

        private void codHealthBox_TextChanged(object sender, EventArgs e)
        {
            codHealth = (float)codHealthBox.Value;
        }
    }
}
