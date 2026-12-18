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
            codSpriteBox = new TextBox();
            label12 = new Label();
            codOmegaBox = new TextBox();
            codPreview = new PictureBox();
            codLengthBox = new TextBox();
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
            title.Size = new Size(200, 40);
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
            panel2.Controls.Add(codSpriteBox);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(codOmegaBox);
            panel2.Controls.Add(codPreview);
            panel2.Controls.Add(codLengthBox);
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
            // codSpriteBox
            // 
            codSpriteBox.Font = new Font("Sitka Banner", 12F);
            codSpriteBox.Location = new Point(201, 109);
            codSpriteBox.Name = "codSpriteBox";
            codSpriteBox.Size = new Size(165, 28);
            codSpriteBox.TabIndex = 31;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Sitka Small", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(81, 109);
            label12.Name = "label12";
            label12.Size = new Size(70, 28);
            label12.TabIndex = 30;
            label12.Text = "Sprite";
            // 
            // codOmegaBox
            // 
            codOmegaBox.Font = new Font("Sitka Banner", 12F);
            codOmegaBox.Location = new Point(201, 214);
            codOmegaBox.Name = "codOmegaBox";
            codOmegaBox.Size = new Size(165, 28);
            codOmegaBox.TabIndex = 29;
            // 
            // codPreview
            // 
            codPreview.Location = new Point(250, 299);
            codPreview.Name = "codPreview";
            codPreview.Size = new Size(150, 150);
            codPreview.TabIndex = 22;
            codPreview.TabStop = false;
            // 
            // codLengthBox
            // 
            codLengthBox.Font = new Font("Sitka Banner", 12F);
            codLengthBox.Location = new Point(201, 179);
            codLengthBox.Name = "codLengthBox";
            codLengthBox.Size = new Size(165, 28);
            codLengthBox.TabIndex = 28;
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
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Small", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(81, 249);
            label1.Name = "label1";
            label1.Size = new Size(80, 28);
            label1.TabIndex = 27;
            label1.Text = "Weight";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Small", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(81, 214);
            label2.Name = "label2";
            label2.Size = new Size(88, 28);
            label2.TabIndex = 26;
            label2.Text = "Omega3";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Sitka Small", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(81, 179);
            label8.Name = "label8";
            label8.Size = new Size(78, 28);
            label8.TabIndex = 25;
            label8.Text = "Length";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Sitka Small", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(81, 144);
            label11.Name = "label11";
            label11.Size = new Size(68, 28);
            label11.TabIndex = 24;
            label11.Text = "Name";
            // 
            // codWeightBox
            // 
            codWeightBox.Font = new Font("Sitka Banner", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            codWeightBox.Location = new Point(201, 249);
            codWeightBox.Name = "codWeightBox";
            codWeightBox.Size = new Size(165, 28);
            codWeightBox.TabIndex = 22;
            // 
            // codNameBox
            // 
            codNameBox.Font = new Font("Sitka Banner", 12F);
            codNameBox.Location = new Point(201, 144);
            codNameBox.Name = "codNameBox";
            codNameBox.Size = new Size(165, 28);
            codNameBox.TabIndex = 23;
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
        private TextBox codSpriteBox;
        private Label label12;
        private TextBox codOmegaBox;
        private TextBox codLengthBox;
        private Label label1;
        private Label label2;
        private Label label8;
        private Label label11;
        private NumericUpDown codWeightBox;
        private TextBox codNameBox;
    }
}
