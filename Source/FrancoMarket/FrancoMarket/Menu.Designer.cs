namespace FrancoMarket
{
    partial class Menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            panel1 = new Panel();
            loginPanel = new Panel();
            user = new Label();
            usernameInput = new TextBox();
            login = new Button();
            word = new Label();
            passwordInput = new TextBox();
            adminPanel = new Panel();
            access = new Button();
            pass = new Label();
            passwordBox = new TextBox();
            adminButton = new Button();
            pictureBox1 = new PictureBox();
            loginButton = new Button();
            panel1.SuspendLayout();
            loginPanel.SuspendLayout();
            adminPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Turquoise;
            panel1.Controls.Add(loginPanel);
            panel1.Controls.Add(adminPanel);
            panel1.Controls.Add(adminButton);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(loginButton);
            panel1.Location = new Point(230, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(400, 880);
            panel1.TabIndex = 0;
            // 
            // loginPanel
            // 
            loginPanel.BackColor = Color.LightSeaGreen;
            loginPanel.Controls.Add(user);
            loginPanel.Controls.Add(usernameInput);
            loginPanel.Controls.Add(login);
            loginPanel.Controls.Add(word);
            loginPanel.Controls.Add(passwordInput);
            loginPanel.Location = new Point(50, 470);
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(300, 150);
            loginPanel.TabIndex = 5;
            loginPanel.Visible = false;
            // 
            // user
            // 
            user.AutoSize = true;
            user.Font = new Font("Sitka Small", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            user.Location = new Point(7, 28);
            user.Name = "user";
            user.Size = new Size(91, 23);
            user.TabIndex = 6;
            user.Text = "Username";
            // 
            // usernameInput
            // 
            usernameInput.Font = new Font("Sitka Small", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            usernameInput.Location = new Point(100, 25);
            usernameInput.Name = "usernameInput";
            usernameInput.Size = new Size(180, 28);
            usernameInput.TabIndex = 5;
            // 
            // login
            // 
            login.BackColor = Color.Honeydew;
            login.Font = new Font("Sitka Small", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login.ForeColor = SystemColors.ControlText;
            login.ImageAlign = ContentAlignment.TopLeft;
            login.Location = new Point(100, 102);
            login.Name = "login";
            login.Size = new Size(100, 35);
            login.TabIndex = 4;
            login.Text = "Confirm";
            login.UseVisualStyleBackColor = false;
            login.Click += login_Click;
            // 
            // word
            // 
            word.AutoSize = true;
            word.Font = new Font("Sitka Small", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            word.Location = new Point(7, 72);
            word.Name = "word";
            word.Size = new Size(87, 23);
            word.TabIndex = 1;
            word.Text = "Password";
            // 
            // passwordInput
            // 
            passwordInput.Font = new Font("Sitka Small", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passwordInput.Location = new Point(100, 69);
            passwordInput.Name = "passwordInput";
            passwordInput.Size = new Size(180, 28);
            passwordInput.TabIndex = 0;
            // 
            // adminPanel
            // 
            adminPanel.BackColor = Color.LightSeaGreen;
            adminPanel.Controls.Add(access);
            adminPanel.Controls.Add(pass);
            adminPanel.Controls.Add(passwordBox);
            adminPanel.Location = new Point(50, 470);
            adminPanel.Name = "adminPanel";
            adminPanel.Size = new Size(300, 150);
            adminPanel.TabIndex = 3;
            adminPanel.Visible = false;
            // 
            // access
            // 
            access.BackColor = Color.Honeydew;
            access.Font = new Font("Sitka Small", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            access.ForeColor = SystemColors.ControlText;
            access.ImageAlign = ContentAlignment.TopLeft;
            access.Location = new Point(100, 80);
            access.Name = "access";
            access.Size = new Size(100, 35);
            access.TabIndex = 4;
            access.Text = "Confirm";
            access.UseVisualStyleBackColor = false;
            access.Click += access_Click;
            // 
            // pass
            // 
            pass.AutoSize = true;
            pass.Font = new Font("Sitka Small", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pass.Location = new Point(60, 13);
            pass.Name = "pass";
            pass.Size = new Size(87, 23);
            pass.TabIndex = 1;
            pass.Text = "Password";
            // 
            // passwordBox
            // 
            passwordBox.Font = new Font("Sitka Small", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passwordBox.Location = new Point(60, 40);
            passwordBox.Name = "passwordBox";
            passwordBox.Size = new Size(180, 28);
            passwordBox.TabIndex = 0;
            // 
            // adminButton
            // 
            adminButton.BackColor = Color.Honeydew;
            adminButton.Font = new Font("Sitka Small", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            adminButton.ForeColor = SystemColors.ControlText;
            adminButton.ImageAlign = ContentAlignment.TopLeft;
            adminButton.Location = new Point(125, 415);
            adminButton.Name = "adminButton";
            adminButton.Size = new Size(150, 50);
            adminButton.TabIndex = 2;
            adminButton.Text = "Admin";
            adminButton.UseVisualStyleBackColor = false;
            adminButton.Click += adminButton_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-92, -40);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(612, 320);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // loginButton
            // 
            loginButton.BackColor = Color.Honeydew;
            loginButton.Font = new Font("Sitka Small", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loginButton.ForeColor = SystemColors.ControlText;
            loginButton.ImageAlign = ContentAlignment.TopLeft;
            loginButton.Location = new Point(125, 350);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(150, 50);
            loginButton.TabIndex = 1;
            loginButton.Text = "Login";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += loginButton_Click;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleTurquoise;
            ClientSize = new Size(864, 641);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximumSize = new Size(880, 680);
            MinimumSize = new Size(880, 680);
            Name = "Menu";
            Text = "Menu";
            panel1.ResumeLayout(false);
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            adminPanel.ResumeLayout(false);
            adminPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Button loginButton;
        private Button adminButton;
        private Panel adminPanel;
        private Button access;
        private Label pass;
        private TextBox passwordBox;
        private Panel loginPanel;
        private Label user;
        private TextBox usernameInput;
        private Button login;
        private Label word;
        private TextBox passwordInput;
    }
}
