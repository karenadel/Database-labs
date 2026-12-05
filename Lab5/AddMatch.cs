using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab5DB
{
    public partial class AddMatch : Form
    {
        Controller controllerObj;
        public AddMatch()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadTeams1();
            LoadTeams2();
        }
        private void LoadTeams1()
        {
            DataTable dt = controllerObj.getTeams();

            cmbTeam1.DataSource = dt;
            cmbTeam1.DisplayMember = "Name";
            cmbTeam1.ValueMember = "TeamID";
        }
        private void LoadTeams2()
        {
            DataTable dt = controllerObj.getTeams();

            cmbTeam2.DataSource = dt;
            cmbTeam2.DisplayMember = "Name";
            cmbTeam2.ValueMember = "TeamID";
        }
      
        private void btnAdd_Click(object sender, EventArgs e)
        {
            int score1 = Convert.ToInt32(numTeam1.Value);
            int score2 = Convert.ToInt32(numTeam2.Value);
            int team1 = Convert.ToInt32(cmbTeam1.SelectedValue);
            int team2 = Convert.ToInt32(cmbTeam2.SelectedValue); 
            if (team1 == team2) {
                MessageBox.Show("A team CANNOT play against itself");
                return;
            }
            //DataTable dt = controllerObj.isThereAMatch(team1, team2);
            //if (dt.Rows.Count > 0) { MessageBox.Show("These 2 teams already played with eachother. Can't add a match."); return; }
            ////////////////handle a match with same 2 teams/////////////////////////////////////
            int result=controllerObj.InsertMatch(team1, team2, score1, score2);

            if (result == 0) MessageBox.Show("Insertion failed!");
            else MessageBox.Show("Insertion successful!");
        }
    }
}
