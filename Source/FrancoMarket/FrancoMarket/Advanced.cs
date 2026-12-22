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
    public partial class Advanced : Form
    {
        string name;
        float power;
        float accuracy;
        int type; //0 offensive, 1 defensive, 2 support
        string skillPath = $"{Directory.GetCurrentDirectory()}/resources/mosse/mosse.txt";
        public List<Mossa> schmooves = new List<Mossa>();
        public List<string> statuses = new List<string>();

        public Advanced()
        {
            InitializeComponent();

            if (!Path.Exists(skillPath))
            {
                File.Create(skillPath);
            }
            schmooves = merluzzi.Utility.ParseMoveFile(skillPath);
            
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void skillNameBox_TextChanged(object sender, EventArgs e)
        {
            name = skillNameBox.Text;
        }

        private void skillTypeBox_ValueChanged(object sender, EventArgs e)
        {
            type = (int)skillTypeBox.Value;
        }

        private void skillPowerBox_ValueChanged(object sender, EventArgs e)
        {
            power = (float)skillPowerBox.Value;
        }

        private void skillAccuracyBox_ValueChanged(object sender, EventArgs e)
        {
            accuracy = (float)skillAccuracyBox.Value;
        }

        private void Advanced_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (name == string.Empty) return;
            merluzzi.Mossa schmoove = new Mossa(name, type, power, accuracy, statuses);
            schmooves.Add(schmoove);

            merluzzi.Utility.SaveMoveFile(skillPath, schmooves);
        }
    }
}
