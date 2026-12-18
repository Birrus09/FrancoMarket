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
            naame = new Label();
            user = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Turquoise;
            panel1.Controls.Add(naame);
            panel1.Controls.Add(user);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(400, 710);
            panel1.TabIndex = 1;
            // 
            // naame
            // 
            naame.AutoSize = true;
            naame.Font = new Font("Yu Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            naame.Location = new Point(41, 44);
            naame.Name = "naame";
            naame.Size = new Size(75, 31);
            naame.TabIndex = 8;
            naame.Text = "name";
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
            Name = "Modes";
            Text = "Modes";
            FormClosed += Modes_FormClosed;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label naame;
        private Label user;
    }
}
