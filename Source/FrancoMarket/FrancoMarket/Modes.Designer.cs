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
            button2 = new Button();
            button1 = new Button();
            button3 = new Button();
            button4 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Turquoise;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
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
            // button2
            // 
            button2.Location = new Point(617, 204);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 3;
            button2.Text = "Gioca";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(617, 123);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Scommetti";
            button1.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(563, 287);
            button3.Name = "button3";
            button3.Size = new Size(182, 23);
            button3.TabIndex = 4;
            button3.Text = "Lago dei merluzzi";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(563, 354);
            button4.Name = "button4";
            button4.Size = new Size(182, 23);
            button4.TabIndex = 5;
            button4.Text = "Vedi collezione";
            button4.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(578, 574);
            label2.Name = "label2";
            label2.Size = new Size(167, 15);
            label2.TabIndex = 6;
            label2.Text = "qua vedi i tuoi 3 merluzzi attivi";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 167);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 11;
            label3.Text = "ELO:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 247);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 12;
            label4.Text = "W/D/L:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(29, 334);
            label5.Name = "label5";
            label5.Size = new Size(98, 15);
            label5.TabIndex = 13;
            label5.Text = "Valore collezione:";
            // 
            // Modes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleTurquoise;
            ClientSize = new Size(924, 671);
            Controls.Add(label2);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(panel1);
            Name = "Modes";
            Text = "Modes";
            FormClosed += Modes_FormClosed;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label user;
        private Label label1;
        private Label nameLabel;
        private Button button2;
        private Label label4;
        private Label label3;
        private Button button1;
        private Button button3;
        private Button button4;
        private Label label2;
        private Label label5;
    }
}
