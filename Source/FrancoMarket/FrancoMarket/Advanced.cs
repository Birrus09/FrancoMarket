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
        public List<Mossa> selected = new List<Mossa>();

        public Admin admin;

        public Advanced()
        {
            InitializeComponent();

            if (!Path.Exists(skillPath))
            {
                File.Create(skillPath);
            }
            schmooves = merluzzi.Utility.ParseMoveFile(skillPath);

            moves.Items.AddRange(schmooves.Select(x => x.name).ToArray());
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
            if (name == null || name == string.Empty) return;
            merluzzi.Mossa schmoove = new Mossa(name, type, power, accuracy, statuses);
            schmooves.Add(schmoove);
            moves.Items.Add(schmoove.name);

            merluzzi.Utility.SaveMoveFile(skillPath, schmooves);
        }

        private void Advanced_FormClosed(object sender, FormClosedEventArgs e)
        {
            admin.mooves = selected;
        }

        private void moves_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            int count = moves.CheckedIndices.Count;

            if (e.NewValue == CheckState.Checked && count >= 3)
            {
                e.NewValue = CheckState.Unchecked;
                MessageBox.Show("You can only select up to 3 moves");
            }
            else
            {
                string selectedMoveName = moves.Items[e.Index].ToString();
                Mossa selectedMove = schmooves.FirstOrDefault(m => m.name == selectedMoveName);
                if (selectedMove != null)
                {
                    if (e.NewValue == CheckState.Checked)
                    {
                        selected.Add(selectedMove);
                    }
                    else
                    {
                        selected.Remove(selectedMove);
                    }
                }
            }
        }
    }
}
