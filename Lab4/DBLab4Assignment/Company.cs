using System.Data;
using System.Net;
using System.Runtime.Intrinsics.X86;
using System.Xml.Linq;

namespace DBLab4Assignment
{
    public partial class Company : Form
    {
        Controller controllerObj;
        public Company()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void Company_Load(object sender, EventArgs e)
        {
            cmbRelationship.SelectedIndex = -1;
        }

        private void btnInsertDependent_Click(object sender, EventArgs e)
        {
            if (txtSSN.Text == "" || txtDepName.Text == "")
            {
                MessageBox.Show("SSN and Dependent name can not be empty\nInsertion failed!");
                return;
            }

            bool validDep = txtDepName.Text.All(c => char.IsLetter(c));
            if (!validDep || txtDepName.Text.Length < 2 || txtDepName.Text.Length > 30)
            {
                MessageBox.Show("Please enter a valid name: letters only\ngreater than 2 characters\nless than 30 characters\nInsertion failed!");
                return;
            }
            int ssn;
            if (!int.TryParse(txtSSN.Text, out ssn))
            {
                MessageBox.Show("Please enter a valid integer SSN\nInsertion failed!");
                return;
            }


            string DepName = txtDepName.Text;

            string relationship = cmbRelationship.Text;

            string sex = "";
            foreach (Control c in grpSex.Controls)
            {
                if (c is RadioButton rad)
                {
                    if (rad.Checked)
                    {
                        if (rad == radFemale) sex = "F";
                        else sex = "M";
                    }
                }
            }

            string date = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            if (sex == "") { sex = "NULL"; }
            else { sex = $"'{sex}'"; }
            if (date == "") { date = "NULL"; }
            else { date = $"'{date}'"; }
            if (relationship == "") { relationship = "NULL"; }
            else { relationship = $"'{relationship}'"; }

            int result = controllerObj.InsertDependent(ssn, DepName, sex, date, relationship);
            if (result == 0)
            {
                MessageBox.Show("Insertion failed!");
            }
            else
            {
                MessageBox.Show("Insertion succeeded!");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int ssn;
            if (!int.TryParse(txtSearch.Text, out ssn))
            {
                MessageBox.Show("Please enter a valid integer SSN\nSearch Failed!");
                return;
            }
            DataTable dt = controllerObj.SelectEmployee(ssn);
            object Fname = dt.Rows[0][0];
            object Minit = dt.Rows[0][1];
            object Lname = dt.Rows[0][2];
            object Salary = dt.Rows[0][3];
            object Dno = dt.Rows[0][4];

            txtFname.Text = (string)Fname;
            txtMinit.Text = (string)Minit;
            txtLname.Text = (string)Lname;
            numSalary.Value = (int)Salary;
            numDno.Value = (int)Dno;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int ssn;
            if (!int.TryParse(txtSearch.Text, out ssn))
            {
                MessageBox.Show("Please enter a valid integer SSN\nSearch Failed!");
                return;
            }
            String Fname = txtFname.Text;
            String Minit = txtMinit.Text;
            String Lname = txtLname.Text;
            int Salary = (int)numSalary.Value;
            int Dno = (int)numSalary.Value;

            int result = controllerObj.UpdateEmpolyee(ssn, Fname, Lname, Minit, Salary);
            if (result == 0)
            {
                MessageBox.Show("Update failed!");
            }
            else
            {
                MessageBox.Show("Update succeeded!");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            String name = txtDeleteName.Text;
            int ssn;
            if (!int.TryParse(txtDeleteSSn.Text, out ssn))
            {
                MessageBox.Show("Please enter a valid integer SSN\nSearch Failed!");
                return;
            }
            int result = controllerObj.DeleteDependent(ssn, name);
            if (result == 0)
            {
                MessageBox.Show("Delete failed!");
            }
            else
            {
                MessageBox.Show("Delete succeeded!");
            }
        }

        private void btnSalaries_Click(object sender, EventArgs e)
        {
            string loc = txtSearchSalary.Text;
            DataTable dt = controllerObj.SelectSalaries(loc);
            int cnt = 0;
            for (int c = 0; c < dt.Rows.Count; c++)
            {
                
                object x= dt.Rows[c][0];
                cnt += (int)x;

            }
            txtDisplaySalary.Text = cnt.ToString();
        }

        private void btnDataGrid_Click(object sender, EventArgs e)
        {
            string loc = txtSearchSalary.Text;
            DataTable dt = controllerObj.SelectDepnameSalaryName(loc);
            DataDisplay.DataSource = dt;
            DataDisplay.Refresh();
        }
    }
}
