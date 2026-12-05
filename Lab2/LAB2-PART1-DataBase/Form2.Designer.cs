namespace LAB2_PART1_DataBase
{
    partial class Form2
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
            lblTask = new Label();
            txtTask = new TextBox();
            lblAssign = new Label();
            cmbAssign = new ComboBox();
            lblRating = new Label();
            txtRating = new TextBox();
            grpPriority = new GroupBox();
            radNorm = new RadioButton();
            radHigh = new RadioButton();
            grpTag = new GroupBox();
            radTest = new RadioButton();
            radBugFix = new RadioButton();
            radNewFeat = new RadioButton();
            btnAddTask = new Button();
            grdHighPri = new DataGridView();
            colTaskH = new DataGridViewTextBoxColumn();
            colAssignedH = new DataGridViewTextBoxColumn();
            colTagH = new DataGridViewTextBoxColumn();
            grdNormPri = new DataGridView();
            colTaskN = new DataGridViewTextBoxColumn();
            colAssignN = new DataGridViewTextBoxColumn();
            colTagN = new DataGridViewTextBoxColumn();
            lblHighPri = new Label();
            lblNormPri = new Label();
            grpPriority.SuspendLayout();
            grpTag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdHighPri).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grdNormPri).BeginInit();
            SuspendLayout();
            // 
            // lblTask
            // 
            lblTask.AutoSize = true;
            lblTask.Location = new Point(12, 24);
            lblTask.Name = "lblTask";
            lblTask.Size = new Size(33, 15);
            lblTask.TabIndex = 0;
            lblTask.Text = "Task:";
            // 
            // txtTask
            // 
            txtTask.Location = new Point(51, 12);
            txtTask.Multiline = true;
            txtTask.Name = "txtTask";
            txtTask.Size = new Size(164, 36);
            txtTask.TabIndex = 1;
            // 
            // lblAssign
            // 
            lblAssign.AutoSize = true;
            lblAssign.Location = new Point(12, 84);
            lblAssign.Name = "lblAssign";
            lblAssign.Size = new Size(61, 15);
            lblAssign.TabIndex = 2;
            lblAssign.Text = "Assign To:";
            // 
            // cmbAssign
            // 
            cmbAssign.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAssign.FormattingEnabled = true;
            cmbAssign.Location = new Point(79, 81);
            cmbAssign.Name = "cmbAssign";
            cmbAssign.Size = new Size(121, 23);
            cmbAssign.TabIndex = 3;
            cmbAssign.SelectedIndexChanged += cmbAssign_SelectedIndexChanged;
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Location = new Point(222, 87);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(44, 15);
            lblRating.TabIndex = 4;
            lblRating.Text = "Rating:";
            // 
            // txtRating
            // 
            txtRating.Location = new Point(272, 81);
            txtRating.MaxLength = 1;
            txtRating.Name = "txtRating";
            txtRating.ReadOnly = true;
            txtRating.Size = new Size(39, 23);
            txtRating.TabIndex = 5;
            // 
            // grpPriority
            // 
            grpPriority.Controls.Add(radNorm);
            grpPriority.Controls.Add(radHigh);
            grpPriority.Location = new Point(34, 158);
            grpPriority.Name = "grpPriority";
            grpPriority.Size = new Size(166, 100);
            grpPriority.TabIndex = 6;
            grpPriority.TabStop = false;
            grpPriority.Text = "Priority";
            // 
            // radNorm
            // 
            radNorm.AutoSize = true;
            radNorm.Location = new Point(11, 52);
            radNorm.Name = "radNorm";
            radNorm.Size = new Size(65, 19);
            radNorm.TabIndex = 1;
            radNorm.Text = "Normal";
            radNorm.UseVisualStyleBackColor = true;
            // 
            // radHigh
            // 
            radHigh.AutoSize = true;
            radHigh.Checked = true;
            radHigh.Location = new Point(11, 27);
            radHigh.Name = "radHigh";
            radHigh.Size = new Size(51, 19);
            radHigh.TabIndex = 0;
            radHigh.TabStop = true;
            radHigh.Text = "High";
            radHigh.UseVisualStyleBackColor = true;
            // 
            // grpTag
            // 
            grpTag.Controls.Add(radTest);
            grpTag.Controls.Add(radBugFix);
            grpTag.Controls.Add(radNewFeat);
            grpTag.Location = new Point(222, 158);
            grpTag.Name = "grpTag";
            grpTag.Size = new Size(166, 100);
            grpTag.TabIndex = 7;
            grpTag.TabStop = false;
            grpTag.Text = "Tag";
            // 
            // radTest
            // 
            radTest.AutoSize = true;
            radTest.Location = new Point(7, 75);
            radTest.Name = "radTest";
            radTest.Size = new Size(46, 19);
            radTest.TabIndex = 3;
            radTest.Text = "Test";
            radTest.UseVisualStyleBackColor = true;
            // 
            // radBugFix
            // 
            radBugFix.AutoSize = true;
            radBugFix.Location = new Point(7, 50);
            radBugFix.Name = "radBugFix";
            radBugFix.Size = new Size(65, 19);
            radBugFix.TabIndex = 2;
            radBugFix.Text = "Bug-Fix";
            radBugFix.UseVisualStyleBackColor = true;
            // 
            // radNewFeat
            // 
            radNewFeat.AutoSize = true;
            radNewFeat.Checked = true;
            radNewFeat.Location = new Point(7, 27);
            radNewFeat.Name = "radNewFeat";
            radNewFeat.Size = new Size(93, 19);
            radNewFeat.TabIndex = 1;
            radNewFeat.TabStop = true;
            radNewFeat.Text = "New-Feature";
            radNewFeat.UseVisualStyleBackColor = true;
            // 
            // btnAddTask
            // 
            btnAddTask.Location = new Point(409, 235);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(75, 23);
            btnAddTask.TabIndex = 8;
            btnAddTask.Text = "Add Task";
            btnAddTask.UseVisualStyleBackColor = true;
            btnAddTask.Click += btnAddTask_Click;
            // 
            // grdHighPri
            // 
            grdHighPri.AllowUserToAddRows = false;
            grdHighPri.AllowUserToDeleteRows = false;
            grdHighPri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdHighPri.Columns.AddRange(new DataGridViewColumn[] { colTaskH, colAssignedH, colTagH });
            grdHighPri.Location = new Point(12, 288);
            grdHighPri.Name = "grdHighPri";
            grdHighPri.ReadOnly = true;
            grdHighPri.RowHeadersWidth = 5;
            grdHighPri.Size = new Size(326, 142);
            grdHighPri.TabIndex = 9;
            grdHighPri.CellClick += grdHighPri_CellClick;
            // 
            // colTaskH
            // 
            colTaskH.HeaderText = "Task";
            colTaskH.Name = "colTaskH";
            colTaskH.ReadOnly = true;
            // 
            // colAssignedH
            // 
            colAssignedH.HeaderText = "AssignedTo";
            colAssignedH.Name = "colAssignedH";
            colAssignedH.ReadOnly = true;
            // 
            // colTagH
            // 
            colTagH.HeaderText = "Tag";
            colTagH.Name = "colTagH";
            colTagH.ReadOnly = true;
            // 
            // grdNormPri
            // 
            grdNormPri.AllowUserToAddRows = false;
            grdNormPri.AllowUserToDeleteRows = false;
            grdNormPri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdNormPri.Columns.AddRange(new DataGridViewColumn[] { colTaskN, colAssignN, colTagN });
            grdNormPri.Location = new Point(344, 288);
            grdNormPri.Name = "grdNormPri";
            grdNormPri.ReadOnly = true;
            grdNormPri.RowHeadersWidth = 5;
            grdNormPri.Size = new Size(320, 142);
            grdNormPri.TabIndex = 10;
            grdNormPri.CellClick += grdNormPri_CellClick;
            // 
            // colTaskN
            // 
            colTaskN.HeaderText = "Task";
            colTaskN.Name = "colTaskN";
            colTaskN.ReadOnly = true;
            // 
            // colAssignN
            // 
            colAssignN.HeaderText = "AssignedTo";
            colAssignN.Name = "colAssignN";
            colAssignN.ReadOnly = true;
            // 
            // colTagN
            // 
            colTagN.HeaderText = "Tag";
            colTagN.Name = "colTagN";
            colTagN.ReadOnly = true;
            // 
            // lblHighPri
            // 
            lblHighPri.AutoSize = true;
            lblHighPri.Font = new Font("Comic Sans MS", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblHighPri.ForeColor = Color.Firebrick;
            lblHighPri.Location = new Point(98, 266);
            lblHighPri.Name = "lblHighPri";
            lblHighPri.Size = new Size(91, 19);
            lblHighPri.TabIndex = 11;
            lblHighPri.Text = "High Priority";
            // 
            // lblNormPri
            // 
            lblNormPri.AutoSize = true;
            lblNormPri.Font = new Font("Comic Sans MS", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNormPri.Location = new Point(411, 266);
            lblNormPri.Name = "lblNormPri";
            lblNormPri.Size = new Size(107, 19);
            lblNormPri.TabIndex = 12;
            lblNormPri.Text = "Normal Priority";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(776, 524);
            Controls.Add(lblNormPri);
            Controls.Add(lblHighPri);
            Controls.Add(grdNormPri);
            Controls.Add(grdHighPri);
            Controls.Add(btnAddTask);
            Controls.Add(grpTag);
            Controls.Add(grpPriority);
            Controls.Add(txtRating);
            Controls.Add(lblRating);
            Controls.Add(cmbAssign);
            Controls.Add(lblAssign);
            Controls.Add(txtTask);
            Controls.Add(lblTask);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            grpPriority.ResumeLayout(false);
            grpPriority.PerformLayout();
            grpTag.ResumeLayout(false);
            grpTag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdHighPri).EndInit();
            ((System.ComponentModel.ISupportInitialize)grdNormPri).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTask;
        private TextBox txtTask;
        private Label lblAssign;
        private ComboBox cmbAssign;
        private Label lblRating;
        private TextBox txtRating;
        private GroupBox grpPriority;
        private GroupBox grpTag;
        private RadioButton radNorm;
        private RadioButton radHigh;
        private RadioButton radTest;
        private RadioButton radBugFix;
        private RadioButton radNewFeat;
        private Button btnAddTask;
        private DataGridView grdHighPri;
        private DataGridView grdNormPri;
        private Label lblHighPri;
        private Label lblNormPri;
        private DataGridViewTextBoxColumn colTaskH;
        private DataGridViewTextBoxColumn colAssignedH;
        private DataGridViewTextBoxColumn colTagH;
        private DataGridViewTextBoxColumn colTaskN;
        private DataGridViewTextBoxColumn colAssignN;
        private DataGridViewTextBoxColumn colTagN;
    }
}