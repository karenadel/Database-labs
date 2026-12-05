namespace Lab5DB
{
    partial class AddMatch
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
            cmbTeam1 = new ComboBox();
            cmbTeam2 = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            btnAdd = new Button();
            numTeam1 = new NumericUpDown();
            numTeam2 = new NumericUpDown();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)numTeam1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTeam2).BeginInit();
            SuspendLayout();
            // 
            // cmbTeam1
            // 
            cmbTeam1.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTeam1.FormattingEnabled = true;
            cmbTeam1.Location = new Point(112, 56);
            cmbTeam1.Name = "cmbTeam1";
            cmbTeam1.Size = new Size(121, 23);
            cmbTeam1.TabIndex = 0;
            // 
            // cmbTeam2
            // 
            cmbTeam2.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTeam2.FormattingEnabled = true;
            cmbTeam2.Location = new Point(352, 56);
            cmbTeam2.Name = "cmbTeam2";
            cmbTeam2.Size = new Size(121, 23);
            cmbTeam2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(61, 64);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 2;
            label1.Text = "Team 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(301, 64);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 3;
            label2.Text = "Team 2";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(229, 186);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add Match";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // numTeam1
            // 
            numTeam1.Location = new Point(112, 110);
            numTeam1.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numTeam1.Name = "numTeam1";
            numTeam1.ReadOnly = true;
            numTeam1.Size = new Size(48, 23);
            numTeam1.TabIndex = 5;
            // 
            // numTeam2
            // 
            numTeam2.Location = new Point(352, 112);
            numTeam2.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numTeam2.Name = "numTeam2";
            numTeam2.ReadOnly = true;
            numTeam2.Size = new Size(48, 23);
            numTeam2.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(61, 118);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 7;
            label3.Text = "Score 1";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(301, 118);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 8;
            label4.Text = "Score 2";
            // 
            // AddMatch
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(566, 312);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(numTeam2);
            Controls.Add(numTeam1);
            Controls.Add(btnAdd);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbTeam2);
            Controls.Add(cmbTeam1);
            Name = "AddMatch";
            Text = "AddMatch";
            ((System.ComponentModel.ISupportInitialize)numTeam1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTeam2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbTeam1;
        private ComboBox cmbTeam2;
        private Label label1;
        private Label label2;
        private Button btnAdd;
        private NumericUpDown numTeam1;
        private NumericUpDown numTeam2;
        private Label label3;
        private Label label4;
    }
}