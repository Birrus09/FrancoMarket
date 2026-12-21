namespace FrancoMarket
{
    partial class Modes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            nameLabel = new Label();
            label1 = new Label();
            user = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Turquoise;
            panel1.Controls.Add(nameLabel);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(user);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(400, 710);
            panel1.TabIndex = 1;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Sitka Small", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nameLabel.Location = new Point(57, 45);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(89, 35);
            nameLabel.TabIndex = 10;
            nameLabel.Text = "label2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Small", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 95);
            label1.Name = "label1";
            label1.Size = new Size(258, 23);
            label1.TabIndex = 9;
            label1.Text = "Feared betting man of the east";
            // 
            // user
            // 
            user.AutoSize = true;
            user.Font = new Font("Sitka Small", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            user.Location = new Point(12, 21);
            user.Name = "user";
            user.Size = new Size(110, 23);
            user.TabIndex = 7;
            user.Text = "Logged in as";
            // 
            // Modes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleTurquoise;
            ClientSize = new Size(924, 671);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximumSize = new Size(940, 710);
            MinimumSize = new Size(940, 710);
            Name = "Modes";
            Text = "Modes";
            FormClosed += Modes_FormClosed;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label user;
        private Label label1;
        private Label nameLabel;
    }
}
