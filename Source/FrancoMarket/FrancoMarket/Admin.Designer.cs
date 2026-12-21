namespace FrancoMarket
{
    partial class Admin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admin));
            pictureBox1 = new PictureBox();
            createStamp = new Button();
            stampValueBox = new NumericUpDown();
            stampCodeBox = new TextBox();
            title = new Label();
            panel1 = new Panel();
            stampPreview = new PictureBox();
            stampCurrencyBox = new TextBox();
            stampNameBox = new TextBox();
            label10 = new Label();
            label9 = new Label();
            label3 = new Label();
            user = new Label();
            panel2 = new Panel();
            codOmegaBox = new NumericUpDown();
            adv = new Button();
            codLengthBox = new NumericUpDown();
            codPreview = new PictureBox();
            createCod = new Button();
            label1 = new Label();
            label2 = new Label();
            label8 = new Label();
            label11 = new Label();
            codWeightBox = new NumericUpDown();
            codNameBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)stampValueBox).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)stampPreview).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)codOmegaBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)codLengthBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)codPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)codWeightBox).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(727, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(157, 120);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // createStamp
            // 
            createStamp.Font = new Font("Sitka Banner", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            createStamp.Location = new Point(250, 340);
            createStamp.Name = "createStamp";
            createStamp.Size = new Size(130, 40);
            createStamp.TabIndex = 2;
            createStamp.Text = "Create";
            createStamp.UseVisualStyleBackColor = true;
            createStamp.Click += createStamp_Click;
            // 
            // stampValueBox
            // 
            stampValueBox.DecimalPlaces = 2;
            stampValueBox.Font = new Font("Sitka Banner", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            stampValueBox.Location = new Point(150, 250);
            stampValueBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            stampValueBox.Name = "stampValueBox";
            stampValueBox.Size = new Size(165, 28);
            stampValueBox.TabIndex = 5;
            stampValueBox.ValueChanged += stampValueBox_ValueChanged;
            // 
            // stampCodeBox
            // 
            stampCodeBox.Font = new Font("Sitka Banner", 12F);
            stampCodeBox.Location = new Point(150, 145);
            stampCodeBox.Name = "stampCodeBox";
            stampCodeBox.Size = new Size(165, 28);
            stampCodeBox.TabIndex = 9;
            stampCodeBox.TextChanged += stampCodeBox_TextChanged;
            // 
            // title
            // 
            title.AutoSize = true;
            title.BackColor = Color.Maroon;
            title.Font = new Font("Sitka Small", 20.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            title.ForeColor = Color.White;
            title.Location = new Point(350, 40);
            title.Name = "title";
            title.Size = new Size(199, 39);
            title.TabIndex = 16;
            title.Text = "Admin Editor";
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSeaGreen;
            panel1.Controls.Add(stampPreview);
            panel1.Controls.Add(stampCurrencyBox);
            panel1.Controls.Add(stampNameBox);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(user);
            panel1.Controls.Add(createStamp);
            panel1.Controls.Add(stampValueBox);
            panel1.Controls.Add(stampCodeBox);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(450, 460);
            panel1.TabIndex = 17;
            // 
            // stampPreview
            // 
            stampPreview.Location = new Point(45, 299);
            stampPreview.Name = "stampPreview";
            stampPreview.Size = new Size(150, 150);
            stampPreview.SizeMode = PictureBoxSizeMode.Zoom;
            stampPreview.TabIndex = 21;
            stampPreview.TabStop = false;
            // 
            // stampCurrencyBox
            // 
            stampCurrencyBox.Font = new Font("Sitka Banner", 12F);
            stampCurrencyBox.Location = new Point(150, 215);
            stampCurrencyBox.Name = "stampCurrencyBox";
            stampCurrencyBox.Size = new Size(165, 28);
            stampCurrencyBox.TabIndex = 20;
            stampCurrencyBox.TextChanged += stampCurrencyBox_TextChanged;
            // 
            // stampNameBox
            // 
            stampNameBox.Font = new Font("Sitka Banner", 12F);
            stampNameBox.Location = new Point(150, 180);
            stampNameBox.Name = "stampNameBox";
            stampNameBox.Size = new Size(165, 28);
            stampNameBox.TabIndex = 19;
            stampNameBox.TextChanged += stampNameBox_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Sitka Small", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(30, 250);
            label10.Name = "label10";
            label10.Size = new Size(65, 28);
            label10.TabIndex = 18;
            label10.Text = "Value";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Sitka Small", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(30, 215);
            label9.Name = "label9";
            label9.Size = new Size(99, 28);
            label9.TabIndex = 17;
            label9.Text = "Currency";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Sitka Small", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(30, 180);
            label3.Name = "label3";
            label3.Size = new Size(68, 28);
            label3.TabIndex = 16;
            label3.Text = "Name";
            // 
            // user
            // 
            user.AutoSize = true;
            user.Font = new Font("Sitka Small", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            user.Location = new Point(30, 145);
            user.Name = "user";
            user.Size = new Size(59, 28);
            user.TabIndex = 15;
            user.Text = "Code";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Aquamarine;
            panel2.Controls.Add(codOmegaBox);
            panel2.Controls.Add(adv);
            panel2.Controls.Add(codLengthBox);
            panel2.Controls.Add(codPreview);
            panel2.Controls.Add(createCod);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(codWeightBox);
            panel2.Controls.Add(codNameBox);
            panel2.Location = new Point(450, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(450, 460);
            panel2.TabIndex = 18;
            // 
            // codOmegaBox
            // 
            codOmegaBox.Font = new Font("Sitka Banner", 12F);
            codOmegaBox.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            codOmegaBox.Location = new Point(126, 215);
            codOmegaBox.Maximum = new decimal(new int[] { 9, 0, 0, 65536 });
            codOmegaBox.Minimum = new decimal(new int[] { 5, 0, 0, -2147418112 });
            codOmegaBox.Name = "codOmegaBox";
            codOmegaBox.Size = new Size(131, 28);
            codOmegaBox.TabIndex = 42;
            codOmegaBox.ValueChanged += codOmegaBox_ValueChanged;
            // 
            // adv
            // 
            adv.Font = new Font("Sitka Banner", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            adv.Location = new Point(277, 190);
            adv.Name = "adv";
            adv.Size = new Size(130, 31);
            adv.TabIndex = 41;
            adv.Text = "Advanced";
            adv.UseVisualStyleBackColor = true;
            adv.Click += adv_Click;
            // 
            // codLengthBox
            // 
            codLengthBox.DecimalPlaces = 2;
            codLengthBox.Font = new Font("Sitka Banner", 12F);
            codLengthBox.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            codLengthBox.Location = new Point(126, 180);
            codLengthBox.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            codLengthBox.Name = "codLengthBox";
            codLengthBox.Size = new Size(131, 28);
            codLengthBox.TabIndex = 39;
            codLengthBox.Value = new decimal(new int[] { 1, 0, 0, 65536 });
            codLengthBox.ValueChanged += codLengthBox_ValueChanged;
            // 
            // codPreview
            // 
            codPreview.Location = new Point(250, 299);
            codPreview.Name = "codPreview";
            codPreview.Size = new Size(150, 150);
            codPreview.SizeMode = PictureBoxSizeMode.Zoom;
            codPreview.TabIndex = 22;
            codPreview.TabStop = false;
            // 
            // createCod
            // 
            createCod.Font = new Font("Sitka Banner", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            createCod.Location = new Point(70, 340);
            createCod.Name = "createCod";
            createCod.Size = new Size(130, 40);
            createCod.TabIndex = 22;
            createCod.Text = "Create";
            createCod.UseVisualStyleBackColor = true;
            createCod.Click += createCod_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Small", 14.2499981F);
            label1.Location = new Point(20, 250);
            label1.Name = "label1";
            label1.Size = new Size(80, 28);
            label1.TabIndex = 27;
            label1.Text = "Weight";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Small", 14.2499981F);
            label2.Location = new Point(20, 215);
            label2.Name = "label2";
            label2.Size = new Size(88, 28);
            label2.TabIndex = 26;
            label2.Text = "Omega3";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Sitka Small", 14.2499981F);
            label8.Location = new Point(20, 180);
            label8.Name = "label8";
            label8.Size = new Size(78, 28);
            label8.TabIndex = 25;
            label8.Text = "Length";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Sitka Small", 14.2499981F);
            label11.Location = new Point(20, 145);
            label11.Name = "label11";
            label11.Size = new Size(68, 28);
            label11.TabIndex = 24;
            label11.Text = "Name";
            // 
            // codWeightBox
            // 
            codWeightBox.Font = new Font("Sitka Banner", 12F);
            codWeightBox.Location = new Point(126, 251);
            codWeightBox.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            codWeightBox.Name = "codWeightBox";
            codWeightBox.Size = new Size(131, 28);
            codWeightBox.TabIndex = 22;
            codWeightBox.ValueChanged += codWeightBox_ValueChanged;
            // 
            // codNameBox
            // 
            codNameBox.Font = new Font("Sitka Banner", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            codNameBox.Location = new Point(126, 145);
            codNameBox.Name = "codNameBox";
            codNameBox.Size = new Size(131, 28);
            codNameBox.TabIndex = 23;
            codNameBox.TextChanged += codNameBox_TextChanged;
            // 
            // Admin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(title);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximumSize = new Size(900, 500);
            MinimumSize = new Size(900, 500);
            Name = "Admin";
            Text = "Admin";
            FormClosed += Admin_FormClosed;
            Load += Admin_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)stampValueBox).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)stampPreview).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)codOmegaBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)codLengthBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)codPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)codWeightBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button createStamp;
        private NumericUpDown stampValueBox;
        private TextBox stampCodeBox;
        private Label title;
        private Panel panel1;
        private Panel panel2;
        private TextBox stampCurrencyBox;
        private TextBox stampNameBox;
        private Label label10;
        private Label label9;
        private Label label3;
        private Label user;
        private PictureBox stampPreview;
        private Button createCod;
        private PictureBox codPreview;
        private Label label1;
        private Label label2;
        private Label label8;
        private Label label11;
        private NumericUpDown codWeightBox;
        private TextBox codNameBox;
        private Label label4;
        private NumericUpDown codHealthBox;
        private NumericUpDown numericUpDown2;
        private NumericUpDown codLengthBox;
        private Button adv;
        private NumericUpDown codOmegaBox;
    }
}
