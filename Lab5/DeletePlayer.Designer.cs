namespace Lab5DB
{
    partial class DeletePlayer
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
            cmbPlayers = new ComboBox();
            label1 = new Label();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // cmbPlayers
            // 
            cmbPlayers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlayers.FormattingEnabled = true;
            cmbPlayers.Location = new Point(177, 39);
            cmbPlayers.Name = "cmbPlayers";
            cmbPlayers.Size = new Size(121, 23);
            cmbPlayers.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 47);
            label1.Name = "label1";
            label1.Size = new Size(131, 15);
            label1.TabIndex = 1;
            label1.Text = "Select a player to delete";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(138, 110);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // DeletePlayer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(392, 243);
            Controls.Add(btnDelete);
            Controls.Add(label1);
            Controls.Add(cmbPlayers);
            Name = "DeletePlayer";
            Text = "DeletePlayer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbPlayers;
        private Label label1;
        private Button btnDelete;
    }
}