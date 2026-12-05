using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab5DB
{
    public partial class RanksScore : Form
    {
        Controller controllerObj;
        private void LoadPlayers()
        {
            DataTable dt = controllerObj.getPlayers();

            cmbPlayers.DataSource = dt;
            cmbPlayers.DisplayMember = "Name";
            cmbPlayers.ValueMember = "PlayerID";
        }
        private void LoadTeams()
        {
            DataTable dt = controllerObj.getTeams();

            cmbTeams.DataSource = dt;
            cmbTeams.DisplayMember = "Name";
            cmbTeams.ValueMember = "TeamID";
        }
        public RanksScore()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadPlayers();
            LoadTeams();

            DataTable dt = controllerObj.teamsandscores();
            dgTeamAndScores.DataSource = dt;
            dgTeamAndScores.Refresh();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int rank = Convert.ToInt32(numRank.Value);
            int id = Convert.ToInt32(cmbPlayers.SelectedValue);
            int result=controllerObj.updateRank(id, rank);
            if (result == 0) MessageBox.Show("Update failed!");
            else MessageBox.Show("Update successful!");
        }

        private void btnShowPlayers_Click(object sender, EventArgs e)
        {
            int teamid = Convert.ToInt32(cmbTeams.SelectedValue);

            DataTable dt = controllerObj.getTeamPlayers(teamid);
            dgTeamPlayers.DataSource = dt;
            dgTeamPlayers.Refresh();

            DataTable dt2 = controllerObj.getavgrank(teamid);

            int cnt = 0;

            for (int c = 0; c < dt2.Rows.Count; c++)
            {
                int x = Convert.ToInt32(dt2.Rows[c][0]);
                cnt += x;
            }

            if (dt2.Rows.Count > 0)
            {
                float avg = (float)cnt / dt2.Rows.Count;
                txtAvgRank.Text = avg.ToString();
            }
            else
            {
                txtAvgRank.Text = "No rank";
            }
        
    }
    }
}
