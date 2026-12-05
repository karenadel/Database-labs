namespace LAB2_PART1_DataBase
{
    partial class LoginPage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            UsernameLabel = new Label();
            PassLabel = new Label();
            UsernameTextbox = new TextBox();
            PassTextbox = new TextBox();
            warning = new Label();
            warning2 = new Label();
            ShowPassCheck = new CheckBox();
            LoginBtn = new Button();
            ErrorMsg = new Label();
            SuspendLayout();
            // 
            // UsernameLabel
            // 
            UsernameLabel.AutoSize = true;
            UsernameLabel.Location = new Point(89, 79);
            UsernameLabel.Name = "UsernameLabel";
            UsernameLabel.Size = new Size(60, 15);
            UsernameLabel.TabIndex = 0;
            UsernameLabel.Text = "Username";
            // 
            // PassLabel
            // 
            PassLabel.AutoSize = true;
            PassLabel.Location = new Point(89, 110);
            PassLabel.Name = "PassLabel";
            PassLabel.Size = new Size(57, 15);
            PassLabel.TabIndex = 1;
            PassLabel.Text = "Password";
            // 
            // UsernameTextbox
            // 
            UsernameTextbox.Location = new Point(155, 76);
            UsernameTextbox.Name = "UsernameTextbox";
            UsernameTextbox.Size = new Size(150, 23);
            UsernameTextbox.TabIndex = 2;
            // 
            // PassTextbox
            // 
            PassTextbox.Location = new Point(155, 110);
            PassTextbox.Name = "PassTextbox";
            PassTextbox.Size = new Size(150, 23);
            PassTextbox.TabIndex = 3;
            PassTextbox.UseSystemPasswordChar = true;
            // 
            // warning
            // 
            warning.AutoSize = true;
            warning.ForeColor = Color.Red;
            warning.Location = new Point(316, 82);
            warning.Name = "warning";
            warning.Size = new Size(62, 15);
            warning.TabIndex = 4;
            warning.Text = "* Required";
            warning.Visible = false;
            // 
            // warning2
            // 
            warning2.AutoSize = true;
            warning2.ForeColor = Color.Red;
            warning2.Location = new Point(316, 118);
            warning2.Name = "warning2";
            warning2.Size = new Size(62, 15);
            warning2.TabIndex = 5;
            warning2.Text = "* Required";
            warning2.Visible = false;
            // 
            // ShowPassCheck
            // 
            ShowPassCheck.AutoSize = true;
            ShowPassCheck.Location = new Point(89, 170);
            ShowPassCheck.Name = "ShowPassCheck";
            ShowPassCheck.Size = new Size(108, 19);
            ShowPassCheck.TabIndex = 7;
            ShowPassCheck.Text = "Show Password";
            ShowPassCheck.UseVisualStyleBackColor = true;
            ShowPassCheck.CheckedChanged += ShowPassCheck_CheckedChanged;
            // 
            // LoginBtn
            // 
            LoginBtn.Location = new Point(100, 195);
            LoginBtn.Name = "LoginBtn";
            LoginBtn.Size = new Size(75, 23);
            LoginBtn.TabIndex = 8;
            LoginBtn.Text = "Login";
            LoginBtn.UseVisualStyleBackColor = true;
            LoginBtn.Click += LoginBtn_Click;
            // 
            // ErrorMsg
            // 
            ErrorMsg.AutoSize = true;
            ErrorMsg.ForeColor = Color.Red;
            ErrorMsg.Location = new Point(155, 138);
            ErrorMsg.Name = "ErrorMsg";
            ErrorMsg.Size = new Size(169, 15);
            ErrorMsg.TabIndex = 9;
            ErrorMsg.Text = "Wrong Username or Password!";
            ErrorMsg.Visible = false;
            // 
            // LoginPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 293);
            Controls.Add(ErrorMsg);
            Controls.Add(LoginBtn);
            Controls.Add(ShowPassCheck);
            Controls.Add(warning2);
            Controls.Add(warning);
            Controls.Add(PassTextbox);
            Controls.Add(UsernameTextbox);
            Controls.Add(PassLabel);
            Controls.Add(UsernameLabel);
            Name = "LoginPage";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label UsernameLabel;
        private Label PassLabel;
        private TextBox UsernameTextbox;
        private TextBox PassTextbox;
        private Label warning;
        private Label warning2;
        private CheckBox ShowPassCheck;
        private Button LoginBtn;
        private Label ErrorMsg;
    }
}
