namespace Lab5DB
{
    partial class RanksScore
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
            numRank = new NumericUpDown();
            btnUpdate = new Button();
            label1 = new Label();
            label2 = new Label();
            cmbTeams = new ComboBox();
            txtAvgRank = new TextBox();
            label3 = new Label();
            dgTeamPlayers = new DataGridView();
            label4 = new Label();
            dgTeamAndScores = new DataGridView();
            btnShowPlayers = new Button();
            ((System.ComponentModel.ISupportInitialize)numRank).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgTeamPlayers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgTeamAndScores).BeginInit();
            SuspendLayout();
            // 
            // cmbPlayers
            // 
            cmbPlayers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlayers.FormattingEnabled = true;
            cmbPlayers.Location = new Point(12, 40);
            cmbPlayers.Name = "cmbPlayers";
            cmbPlayers.Size = new Size(121, 23);
            cmbPlayers.TabIndex = 0;
            // 
            // numRank
            // 
            numRank.Location = new Point(144, 40);
            numRank.Name = "numRank";
            numRank.ReadOnly = true;
            numRank.Size = new Size(49, 23);
            numRank.TabIndex = 1;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(203, 40);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 22);
            label1.Name = "label1";
            label1.Size = new Size(210, 15);
            label1.TabIndex = 3;
            label1.Text = "Choose a player and update their rank:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 91);
            label2.Name = "label2";
            label2.Size = new Size(127, 15);
            label2.TabIndex = 4;
            label2.Text = "View players in a team:";
            // 
            // cmbTeams
            // 
            cmbTeams.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTeams.FormattingEnabled = true;
            cmbTeams.Location = new Point(12, 109);
            cmbTeams.Name = "cmbTeams";
            cmbTeams.Size = new Size(121, 23);
            cmbTeams.TabIndex = 5;
            // 
            // txtAvgRank
            // 
            txtAvgRank.Enabled = false;
            txtAvgRank.Location = new Point(135, 144);
            txtAvgRank.Name = "txtAvgRank";
            txtAvgRank.Size = new Size(58, 23);
            txtAvgRank.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 152);
            label3.Name = "label3";
            label3.Size = new Size(114, 15);
            label3.TabIndex = 7;
            label3.Text = "Average Player Rank";
            // 
            // dgTeamPlayers
            // 
            dgTeamPlayers.AllowUserToAddRows = false;
            dgTeamPlayers.AllowUserToDeleteRows = false;
            dgTeamPlayers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTeamPlayers.Location = new Point(239, 109);
            dgTeamPlayers.Name = "dgTeamPlayers";
            dgTeamPlayers.ReadOnly = true;
            dgTeamPlayers.Size = new Size(406, 185);
            dgTeamPlayers.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(11, 310);
            label4.Name = "label4";
            label4.Size = new Size(267, 15);
            label4.TabIndex = 9;
            label4.Text = "All team names and average score of all matches:";
            // 
            // dgTeamAndScores
            // 
            dgTeamAndScores.AllowUserToAddRows = false;
            dgTeamAndScores.AllowUserToDeleteRows = false;
            dgTeamAndScores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTeamAndScores.Location = new Point(12, 328);
            dgTeamAndScores.Name = "dgTeamAndScores";
            dgTeamAndScores.ReadOnly = true;
            dgTeamAndScores.Size = new Size(451, 182);
            dgTeamAndScores.TabIndex = 10;
            // 
            // btnShowPlayers
            // 
            btnShowPlayers.Location = new Point(11, 190);
            btnShowPlayers.Name = "btnShowPlayers";
            btnShowPlayers.Size = new Size(88, 23);
            btnShowPlayers.TabIndex = 11;
            btnShowPlayers.Text = "Show Players";
            btnShowPlayers.UseVisualStyleBackColor = true;
            btnShowPlayers.Click += btnShowPlayers_Click;
            // 
            // RanksScore
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(746, 522);
            Controls.Add(btnShowPlayers);
            Controls.Add(dgTeamAndScores);
            Controls.Add(label4);
            Controls.Add(dgTeamPlayers);
            Controls.Add(label3);
            Controls.Add(txtAvgRank);
            Controls.Add(cmbTeams);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnUpdate);
            Controls.Add(numRank);
            Controls.Add(cmbPlayers);
            Name = "RanksScore";
            Text = "RanksScore";
            ((System.ComponentModel.ISupportInitialize)numRank).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgTeamPlayers).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgTeamAndScores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbPlayers;
        private NumericUpDown numRank;
        private Button btnUpdate;
        private Label label1;
        private Label label2;
        private ComboBox cmbTeams;
        private TextBox txtAvgRank;
        private Label label3;
        private DataGridView dgTeamPlayers;
        private Label label4;
        private DataGridView dgTeamAndScores;
        private Button btnShowPlayers;
    }
}