using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LAB2_PART1_DataBase
{

    public partial class Form2 : Form
    {
        private string username;
        private Employee[] employees = new Employee[4];
        public Form2(string username)
        {
            InitializeComponent();
            employees[0] = new Employee("Ahmed", 2);
            employees[1] = new Employee("Mohamed", 4);
            employees[2] = new Employee("Omar", 1);
            employees[3] = new Employee("Rahma", 5);
            this.username = username;
            this.Text = username;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            foreach (var emp in employees)
            {
                cmbAssign.Items.Add(emp.Name);
            }

        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            string tag;
            if (radNewFeat.Checked) tag = "New-Feature";
            else if (radBugFix.Checked) tag = "Bug-Fix";
            else { tag = "Test"; }
            string task = txtTask.Text;
            string selected = (string)cmbAssign.SelectedItem;
            if (radHigh.Checked)
            {
                grdHighPri.Rows.Add(task, selected, tag);
            }
            else
            {
                grdNormPri.Rows.Add(task, selected, tag);
            }
        }

        private void cmbAssign_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = (string)cmbAssign.SelectedItem;
            foreach (var emp in employees)
            {
                if (emp.Name == selected) { txtRating.Text = emp.Rating.ToString(); return; }

            }
        }



        private void grdHighPri_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            string task = grdHighPri.Rows[e.RowIndex].Cells[0].Value.ToString();
            string assign = grdHighPri.Rows[e.RowIndex].Cells[1].Value.ToString(); ;
            string tag = grdHighPri.Rows[e.RowIndex].Cells[2].Value.ToString();

            radHigh.Checked = true;
            txtTask.Text = task;
            if (tag == "New-Feature") radNewFeat.Checked = true;
            else if (tag == "Bug-Fix") radBugFix.Checked = true;
            else radTest.Checked = true;

            if (assign == "Ahmed") cmbAssign.SelectedIndex = 0;
            else if (assign == "Mohamed") cmbAssign.SelectedIndex = 1;
            else if (assign == "Omar") cmbAssign.SelectedIndex = 2;
            else cmbAssign.SelectedIndex = 3;

            grdHighPri.Rows.RemoveAt(e.RowIndex);
 
        }

        private void grdNormPri_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            string task = grdNormPri.Rows[e.RowIndex].Cells[0].Value.ToString();
            string assign = grdNormPri.Rows[e.RowIndex].Cells[1].Value.ToString(); ;
            string tag = grdNormPri.Rows[e.RowIndex].Cells[2].Value.ToString();

            radNorm.Checked = true;
            txtTask.Text = task;
            if (tag == "New-Feature") radNewFeat.Checked = true;
            else if (tag == "Bug-Fix") radBugFix.Checked = true;
            else radTest.Checked = true;

            if (assign == "Ahmed") cmbAssign.SelectedIndex = 0;
            else if (assign == "Mohamed") cmbAssign.SelectedIndex = 1;
            else if (assign == "Omar") cmbAssign.SelectedIndex = 2;
            else cmbAssign.SelectedIndex = 3;

            grdNormPri.Rows.RemoveAt(e.RowIndex);
        }
    }
}
