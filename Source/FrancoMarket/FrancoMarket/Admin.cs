using merluzzi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing;
using System.Linq;
using System.Resources;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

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
        float codLength;
        float codOmega;
        float codWeight;

        public List<Mossa> allMoves = new List<Mossa>();
        public List<Mossa> mooves = new List<Mossa>();
        public List<Merluzzo> cods = new List<Merluzzo>();

        CollezioneDev coll = new CollezioneDev();
        string stampPath = Path.Combine(Directory.GetCurrentDirectory(), "resources", "Francobolli.json");
        string codPath = Path.Combine(Directory.GetCurrentDirectory(), "resources", "Merluzzi.json");
        string movePath = Path.Combine(Directory.GetCurrentDirectory(), "resources", "mosse", "mosse.txt");


        public Admin()
        {
            InitializeComponent();
            coll.load(stampPath);
            allMoves = merluzzi.Utility.ParseMoveFile(movePath);
            cods = merluzzi.Utility.ParseMerluzzoFile(codPath, allMoves);
            codName = codNameBox.Text;
            codWeight = (float)codWeightBox.Value;
            codLength = (float)codLengthBox.Value;
            codOmega = (float)codOmegaBox.Value;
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
            if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), "resources", "sprites", "francobolli", $"{stampCode}.jpg")))
            {
                stampPreview.Load(Path.Combine(Directory.GetCurrentDirectory(), "resources", "sprites", "francobolli", $"{stampCode}.jpg"));
            }
            else
            {
                stampPreview.Image = null;
            }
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
            bool exists = false;
            foreach (var item in coll.Francobolli)
            {
                bool check = item.exists(stampValue, stampName, stampCurrency, stampCode);
                // MessageBox.Show($"Stamp exists: {check}\nWe compared:\n{stampCode}, {stampName}, {stampValue}, {stampCurrency}\nWith:\n{item.id}, {item.nome}, {item.valore}, {item.valuta}");
                if (check)
                {
                    exists = true;
                    break;
                }
            }
            if (!exists)
            {
                Francobollo f = new Francobollo(stampValue, stampName, stampCurrency, stampCode);
                coll.Francobolli.Add(f);
                coll.save(stampPath);
            }
        }

        private void createCod_Click(object sender, EventArgs e)
        {
            //wait until advanced cod creation (maxHealth, moves)
            //Merluzzo m = new Merluzzo(codName, codLength, codOmega, codWeight);
            if (mooves.Count == 0)
            {
                MessageBox.Show("Your cod has NO moves");
                return;
            }
            if (codName == null || codName == string.Empty)
            {
                MessageBox.Show("Your cod has NO name");
                return;
            }
            Merluzzo m = new Merluzzo(mooves, codName, codLength, codWeight, codOmega, 0, 0);
            cods.Add(m);
            merluzzi.Utility.SaveMerluzzoFile(codPath, cods);
            string i = "";
            foreach (var item in cods)
            {
                i += $"{item.Nome}\n";
            }
            MessageBox.Show($"Cods:\n{i}");
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        bool listEnabled = false;
        private void button1_Click(object sender, EventArgs e)
        {
            listEnabled = !listEnabled;
        }

        private void codNameBox_TextChanged(object sender, EventArgs e)
        {
            codName = codNameBox.Text;
        }

        private void codLengthBox_ValueChanged(object sender, EventArgs e)
        {
            codLength = (float)codLengthBox.Value;
        }

        private void codOmegaBox_ValueChanged(object sender, EventArgs e)
        {
            codOmega = (float)codOmegaBox.Value;
        }

        private void codWeightBox_ValueChanged(object sender, EventArgs e)
        {
            codWeight = (float)codWeightBox.Value;
        }

        private void adv_Click(object sender, EventArgs e)
        {
            Advanced adanced = new Advanced();
            adanced.admin = this;
            adanced.ShowDialog();
        }
    }
}
