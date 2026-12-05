namespace DBLab4Assignment
{
    partial class Company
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
            btnInsertDependent = new Button();
            cmbRelationship = new ComboBox();
            label1 = new Label();
            grpSex = new GroupBox();
            radMale = new RadioButton();
            radFemale = new RadioButton();
            dateTimePicker1 = new DateTimePicker();
            label2 = new Label();
            txtSSN = new TextBox();
            txtDepName = new TextBox();
            label3 = new Label();
            label4 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            txtFname = new TextBox();
            txtLname = new TextBox();
            txtMinit = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            numSalary = new NumericUpDown();
            numDno = new NumericUpDown();
            label8 = new Label();
            label9 = new Label();
            txtDeleteSSn = new TextBox();
            btnDelete = new Button();
            txtSearchDataGrid = new TextBox();
            DataDisplay = new DataGridView();
            txtDisplaySalary = new TextBox();
            btnSalaries = new Button();
            btnDataGrid = new Button();
            btnUpdate = new Button();
            txtSearchSalary = new TextBox();
            label10 = new Label();
            txtDeleteName = new TextBox();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            grpSex.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSalary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDno).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DataDisplay).BeginInit();
            SuspendLayout();
            // 
            // btnInsertDependent
            // 
            btnInsertDependent.Location = new Point(719, 299);
            btnInsertDependent.Name = "btnInsertDependent";
            btnInsertDependent.Size = new Size(147, 31);
            btnInsertDependent.TabIndex = 0;
            btnInsertDependent.Text = "Insert Dependent";
            btnInsertDependent.UseVisualStyleBackColor = true;
            btnInsertDependent.Click += btnInsertDependent_Click;
            // 
            // cmbRelationship
            // 
            cmbRelationship.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRelationship.FormattingEnabled = true;
            cmbRelationship.Items.AddRange(new object[] { "Spouse", "Daughter", "Son" });
            cmbRelationship.Location = new Point(757, 148);
            cmbRelationship.Name = "cmbRelationship";
            cmbRelationship.Size = new Size(136, 23);
            cmbRelationship.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(649, 156);
            label1.Name = "label1";
            label1.Size = new Size(72, 15);
            label1.TabIndex = 2;
            label1.Text = "Relationship";
            // 
            // grpSex
            // 
            grpSex.Controls.Add(radMale);
            grpSex.Controls.Add(radFemale);
            grpSex.Location = new Point(649, 195);
            grpSex.Name = "grpSex";
            grpSex.Size = new Size(310, 43);
            grpSex.TabIndex = 3;
            grpSex.TabStop = false;
            grpSex.Text = "Sex";
            // 
            // radMale
            // 
            radMale.AutoSize = true;
            radMale.Location = new Point(179, 18);
            radMale.Name = "radMale";
            radMale.Size = new Size(51, 19);
            radMale.TabIndex = 1;
            radMale.TabStop = true;
            radMale.Text = "Male";
            radMale.UseVisualStyleBackColor = true;
            // 
            // radFemale
            // 
            radFemale.AutoSize = true;
            radFemale.Location = new Point(47, 18);
            radFemale.Name = "radFemale";
            radFemale.Size = new Size(63, 19);
            radFemale.TabIndex = 0;
            radFemale.TabStop = true;
            radFemale.Text = "Female";
            radFemale.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(757, 270);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(649, 278);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 5;
            label2.Text = "BirthDate";
            // 
            // txtSSN
            // 
            txtSSN.Location = new Point(757, 45);
            txtSSN.Name = "txtSSN";
            txtSSN.Size = new Size(136, 23);
            txtSSN.TabIndex = 6;
            // 
            // txtDepName
            // 
            txtDepName.Location = new Point(757, 97);
            txtDepName.Name = "txtDepName";
            txtDepName.Size = new Size(136, 23);
            txtDepName.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(649, 105);
            label3.Name = "label3";
            label3.Size = new Size(100, 15);
            label3.TabIndex = 8;
            label3.Text = "Dependent Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(649, 53);
            label4.Name = "label4";
            label4.Size = new Size(28, 15);
            label4.TabIndex = 9;
            label4.Text = "SSN";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(35, 39);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(298, 23);
            txtSearch.TabIndex = 10;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(351, 39);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 11;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtFname
            // 
            txtFname.Location = new Point(56, 93);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(100, 23);
            txtFname.TabIndex = 12;
            // 
            // txtLname
            // 
            txtLname.Location = new Point(407, 93);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(100, 23);
            txtLname.TabIndex = 13;
            // 
            // txtMinit
            // 
            txtMinit.Location = new Point(233, 93);
            txtMinit.Name = "txtMinit";
            txtMinit.Size = new Size(100, 23);
            txtMinit.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 101);
            label5.Name = "label5";
            label5.Size = new Size(43, 15);
            label5.TabIndex = 15;
            label5.Text = "Fname";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(358, 101);
            label6.Name = "label6";
            label6.Size = new Size(43, 15);
            label6.TabIndex = 16;
            label6.Text = "Lname";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(183, 101);
            label7.Name = "label7";
            label7.Size = new Size(35, 15);
            label7.TabIndex = 17;
            label7.Text = "Minit";
            // 
            // numSalary
            // 
            numSalary.Location = new Point(87, 148);
            numSalary.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numSalary.Name = "numSalary";
            numSalary.Size = new Size(120, 23);
            numSalary.TabIndex = 18;
            // 
            // numDno
            // 
            numDno.Location = new Point(281, 148);
            numDno.Name = "numDno";
            numDno.Size = new Size(120, 23);
            numDno.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(246, 156);
            label8.Name = "label8";
            label8.Size = new Size(29, 15);
            label8.TabIndex = 20;
            label8.Text = "Dno";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(43, 156);
            label9.Name = "label9";
            label9.Size = new Size(38, 15);
            label9.TabIndex = 21;
            label9.Text = "Salary";
            // 
            // txtDeleteSSn
            // 
            txtDeleteSSn.Location = new Point(87, 265);
            txtDeleteSSn.Name = "txtDeleteSSn";
            txtDeleteSSn.Size = new Size(298, 23);
            txtDeleteSSn.TabIndex = 22;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(402, 281);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 23;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtSearchDataGrid
            // 
            txtSearchDataGrid.Location = new Point(106, 378);
            txtSearchDataGrid.Name = "txtSearchDataGrid";
            txtSearchDataGrid.Size = new Size(139, 23);
            txtSearchDataGrid.TabIndex = 24;
            // 
            // DataDisplay
            // 
            DataDisplay.AllowUserToAddRows = false;
            DataDisplay.AllowUserToDeleteRows = false;
            DataDisplay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataDisplay.Location = new Point(12, 407);
            DataDisplay.Name = "DataDisplay";
            DataDisplay.ReadOnly = true;
            DataDisplay.Size = new Size(582, 150);
            DataDisplay.TabIndex = 25;
            // 
            // txtDisplaySalary
            // 
            txtDisplaySalary.Location = new Point(757, 427);
            txtDisplaySalary.Name = "txtDisplaySalary";
            txtDisplaySalary.Size = new Size(100, 23);
            txtDisplaySalary.TabIndex = 26;
            // 
            // btnSalaries
            // 
            btnSalaries.Location = new Point(863, 427);
            btnSalaries.Name = "btnSalaries";
            btnSalaries.Size = new Size(142, 23);
            btnSalaries.TabIndex = 27;
            btnSalaries.Text = "Display total salaries";
            btnSalaries.UseVisualStyleBackColor = true;
            btnSalaries.Click += btnSalaries_Click;
            // 
            // btnDataGrid
            // 
            btnDataGrid.Location = new Point(617, 534);
            btnDataGrid.Name = "btnDataGrid";
            btnDataGrid.Size = new Size(75, 23);
            btnDataGrid.TabIndex = 28;
            btnDataGrid.Text = "Display";
            btnDataGrid.UseVisualStyleBackColor = true;
            btnDataGrid.Click += btnDataGrid_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(200, 187);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 29;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtSearchSalary
            // 
            txtSearchSalary.Location = new Point(757, 398);
            txtSearchSalary.Name = "txtSearchSalary";
            txtSearchSalary.Size = new Size(100, 23);
            txtSearchSalary.TabIndex = 30;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(663, 406);
            label10.Name = "label10";
            label10.Size = new Size(88, 15);
            label10.TabIndex = 31;
            label10.Text = "Search location";
            // 
            // txtDeleteName
            // 
            txtDeleteName.Location = new Point(87, 299);
            txtDeleteName.Name = "txtDeleteName";
            txtDeleteName.Size = new Size(298, 23);
            txtDeleteName.TabIndex = 33;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(12, 307);
            label12.Name = "label12";
            label12.Size = new Size(60, 15);
            label12.TabIndex = 34;
            label12.Text = "DepName";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(12, 273);
            label13.Name = "label13";
            label13.Size = new Size(34, 15);
            label13.TabIndex = 35;
            label13.Text = "ESSN";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(12, 380);
            label14.Name = "label14";
            label14.Size = new Size(88, 15);
            label14.TabIndex = 36;
            label14.Text = "Search location";
            // 
            // Company
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1089, 651);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(txtDeleteName);
            Controls.Add(label10);
            Controls.Add(txtSearchSalary);
            Controls.Add(btnUpdate);
            Controls.Add(btnDataGrid);
            Controls.Add(btnSalaries);
            Controls.Add(txtDisplaySalary);
            Controls.Add(DataDisplay);
            Controls.Add(txtSearchDataGrid);
            Controls.Add(btnDelete);
            Controls.Add(txtDeleteSSn);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(numDno);
            Controls.Add(numSalary);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtMinit);
            Controls.Add(txtLname);
            Controls.Add(txtFname);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtDepName);
            Controls.Add(txtSSN);
            Controls.Add(label2);
            Controls.Add(dateTimePicker1);
            Controls.Add(grpSex);
            Controls.Add(label1);
            Controls.Add(cmbRelationship);
            Controls.Add(btnInsertDependent);
            Name = "Company";
            Text = "Company";
            grpSex.ResumeLayout(false);
            grpSex.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSalary).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDno).EndInit();
            ((System.ComponentModel.ISupportInitialize)DataDisplay).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnInsertDependent;
        private ComboBox cmbRelationship;
        private Label label1;
        private GroupBox grpSex;
        private RadioButton radMale;
        private RadioButton radFemale;
        private DateTimePicker dateTimePicker1;
        private Label label2;
        private TextBox txtSSN;
        private TextBox txtDepName;
        private Label label3;
        private Label label4;
        private TextBox txtSearch;
        private Button btnSearch;
        private TextBox txtFname;
        private TextBox txtLname;
        private TextBox txtMinit;
        private Label label5;
        private Label label6;
        private Label label7;
        private NumericUpDown numSalary;
        private NumericUpDown numDno;
        private Label label8;
        private Label label9;
        private TextBox txtDeleteSSn;
        private Button btnDelete;
        private TextBox txtSearchDataGrid;
        private DataGridView DataDisplay;
        private TextBox txtDisplaySalary;
        private Button btnSalaries;
        private Button btnDataGrid;
        private Button btnUpdate;
        private TextBox txtSearchSalary;
        private Label label10;
        private TextBox txtDeleteName;
        private Label label12;
        private Label label13;
        private Label label14;
    }
}
