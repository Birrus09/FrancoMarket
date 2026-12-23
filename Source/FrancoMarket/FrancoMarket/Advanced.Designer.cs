namespace FrancoMarket
{
    partial class Advanced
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
            moves = new CheckedListBox();
            sprites = new CheckedListBox();
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label10 = new Label();
            skillNameBox = new TextBox();
            skillTypeBox = new NumericUpDown();
            skillPowerBox = new NumericUpDown();
            skillAccuracyBox = new NumericUpDown();
            label11 = new Label();
            pictureBox1 = new PictureBox();
            checkedListBox1 = new CheckedListBox();
            ((System.ComponentModel.ISupportInitialize)skillTypeBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)skillPowerBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)skillAccuracyBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // moves
            // 
            moves.BackColor = Color.Turquoise;
            moves.FormattingEnabled = true;
            moves.Location = new Point(72, 288);
            moves.Name = "moves";
            moves.Size = new Size(250, 220);
            moves.TabIndex = 1;
            moves.ItemCheck += moves_ItemCheck;
            // 
            // sprites
            // 
            sprites.BackColor = Color.Turquoise;
            sprites.FormattingEnabled = true;
            sprites.Items.AddRange(new object[] { "sprite1", "sprite2", "sprite3" });
            sprites.Location = new Point(72, 74);
            sprites.Name = "sprites";
            sprites.Size = new Size(250, 166);
            sprites.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Banner", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(44, 33);
            label1.Name = "label1";
            label1.Size = new Size(56, 28);
            label1.TabIndex = 3;
            label1.Text = "Sprite";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Banner", 14.2499981F);
            label2.Location = new Point(46, 257);
            label2.Name = "label2";
            label2.Size = new Size(58, 28);
            label2.TabIndex = 4;
            label2.Text = "Moves";
            // 
            // button1
            // 
            button1.Location = new Point(403, 489);
            button1.Name = "button1";
            button1.Size = new Size(146, 37);
            button1.TabIndex = 5;
            button1.Text = "Create";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Sitka Banner", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(472, 75);
            label3.Name = "label3";
            label3.Size = new Size(55, 28);
            label3.TabIndex = 6;
            label3.Text = "Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Sitka Banner", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(472, 110);
            label4.Name = "label4";
            label4.Size = new Size(47, 28);
            label4.TabIndex = 7;
            label4.Text = "Type";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Sitka Banner", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(474, 180);
            label5.Name = "label5";
            label5.Size = new Size(75, 28);
            label5.TabIndex = 8;
            label5.Text = "Accuracy";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Sitka Banner", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(409, 230);
            label6.Name = "label6";
            label6.Size = new Size(110, 28);
            label6.TabIndex = 9;
            label6.Text = "Status Effects";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Sitka Banner", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(472, 145);
            label7.Name = "label7";
            label7.Size = new Size(58, 28);
            label7.TabIndex = 10;
            label7.Text = "Power";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Sitka Banner", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(700, 230);
            label8.Name = "label8";
            label8.Size = new Size(90, 28);
            label8.TabIndex = 11;
            label8.Text = "Animation";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Sitka Banner", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(353, 230);
            label10.Name = "label10";
            label10.Size = new Size(0, 28);
            label10.TabIndex = 12;
            label10.Click += label10_Click;
            // 
            // skillNameBox
            // 
            skillNameBox.Font = new Font("Sitka Banner", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            skillNameBox.Location = new Point(642, 76);
            skillNameBox.Name = "skillNameBox";
            skillNameBox.Size = new Size(131, 28);
            skillNameBox.TabIndex = 24;
            skillNameBox.TextChanged += skillNameBox_TextChanged;
            // 
            // skillTypeBox
            // 
            skillTypeBox.Font = new Font("Sitka Banner", 12F);
            skillTypeBox.Location = new Point(642, 110);
            skillTypeBox.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            skillTypeBox.Name = "skillTypeBox";
            skillTypeBox.Size = new Size(131, 28);
            skillTypeBox.TabIndex = 25;
            skillTypeBox.ValueChanged += skillTypeBox_ValueChanged;
            // 
            // skillPowerBox
            // 
            skillPowerBox.DecimalPlaces = 2;
            skillPowerBox.Font = new Font("Sitka Banner", 12F);
            skillPowerBox.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            skillPowerBox.Location = new Point(642, 145);
            skillPowerBox.Name = "skillPowerBox";
            skillPowerBox.Size = new Size(131, 28);
            skillPowerBox.TabIndex = 26;
            skillPowerBox.ValueChanged += skillPowerBox_ValueChanged;
            // 
            // skillAccuracyBox
            // 
            skillAccuracyBox.DecimalPlaces = 2;
            skillAccuracyBox.Font = new Font("Sitka Banner", 12F);
            skillAccuracyBox.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            skillAccuracyBox.Location = new Point(642, 180);
            skillAccuracyBox.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            skillAccuracyBox.Name = "skillAccuracyBox";
            skillAccuracyBox.Size = new Size(131, 28);
            skillAccuracyBox.TabIndex = 27;
            skillAccuracyBox.ValueChanged += skillAccuracyBox_ValueChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Sitka Banner", 20.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(472, 22);
            label11.Name = "label11";
            label11.Size = new Size(140, 39);
            label11.TabIndex = 28;
            label11.Text = "Skill Builder";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.SpringGreen;
            pictureBox1.Location = new Point(629, 279);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(230, 230);
            pictureBox1.TabIndex = 29;
            pictureBox1.TabStop = false;
            // 
            // checkedListBox1
            // 
            checkedListBox1.BackColor = Color.Turquoise;
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Items.AddRange(new object[] { "coming", "soon" });
            checkedListBox1.Location = new Point(411, 288);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(108, 148);
            checkedListBox1.TabIndex = 30;
            // 
            // Advanced
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleTurquoise;
            ClientSize = new Size(884, 559);
            Controls.Add(checkedListBox1);
            Controls.Add(pictureBox1);
            Controls.Add(label11);
            Controls.Add(skillAccuracyBox);
            Controls.Add(skillPowerBox);
            Controls.Add(skillTypeBox);
            Controls.Add(skillNameBox);
            Controls.Add(label10);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(sprites);
            Controls.Add(moves);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximumSize = new Size(900, 598);
            MinimumSize = new Size(900, 598);
            Name = "Advanced";
            Text = "Advanced";
            FormClosed += Advanced_FormClosed;
            Load += Advanced_Load;
            ((System.ComponentModel.ISupportInitialize)skillTypeBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)skillPowerBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)skillAccuracyBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckedListBox moves;
        private CheckedListBox sprites;
        private Label label1;
        private Label label2;
        private Button button1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label10;
        private TextBox skillNameBox;
        private NumericUpDown skillTypeBox;
        private NumericUpDown skillPowerBox;
        private NumericUpDown skillAccuracyBox;
        private Label label11;
        private PictureBox pictureBox1;
        private CheckedListBox checkedListBox1;
    }
}
