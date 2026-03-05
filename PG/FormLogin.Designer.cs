namespace PG
{
    partial class FormLogin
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
            TxtUsername = new TextBox();
            TxtPassword = new TextBox();
            label1 = new Label();
            BtnLogIn = new Button();
            WrongPassword = new Label();
            SuspendLayout();
            // 
            // TxtUsername
            // 
            TxtUsername.Location = new Point(42, 53);
            TxtUsername.Name = "TxtUsername";
            TxtUsername.Size = new Size(317, 27);
            TxtUsername.TabIndex = 0;
            // 
            // TxtPassword
            // 
            TxtPassword.Location = new Point(42, 86);
            TxtPassword.Name = "TxtPassword";
            TxtPassword.PasswordChar = '*';
            TxtPassword.Size = new Size(317, 27);
            TxtPassword.TabIndex = 1;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(7, 9);
            label1.Name = "label1";
            label1.Size = new Size(386, 41);
            label1.TabIndex = 2;
            label1.Text = "Log in om de phones te beheren";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BtnLogIn
            // 
            BtnLogIn.Font = new Font("Segoe UI", 13F);
            BtnLogIn.Location = new Point(42, 119);
            BtnLogIn.Name = "BtnLogIn";
            BtnLogIn.Size = new Size(317, 43);
            BtnLogIn.TabIndex = 3;
            BtnLogIn.Text = "Log in";
            BtnLogIn.UseVisualStyleBackColor = true;
            BtnLogIn.Click += BtnLogIn_Click;
            // 
            // WrongPassword
            // 
            WrongPassword.Location = new Point(365, 56);
            WrongPassword.Name = "WrongPassword";
            WrongPassword.Size = new Size(134, 57);
            WrongPassword.TabIndex = 4;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(511, 199);
            Controls.Add(WrongPassword);
            Controls.Add(BtnLogIn);
            Controls.Add(label1);
            Controls.Add(TxtPassword);
            Controls.Add(TxtUsername);
            Name = "FormLogin";
            Text = "InlogPagina";
            Load += FormLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TxtUsername;
        private TextBox TxtPassword;
        private Label label1;
        private Button BtnLogIn;
        private Label WrongPassword;
    }
}