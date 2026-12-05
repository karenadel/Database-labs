using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab5DB
{
    public partial class DeletePlayer : Form
    {
        Controller controllerObj;
        private void LoadPlayers()
        {
            DataTable dt = controllerObj.getPlayers();

            cmbPlayers.DataSource = dt;
            cmbPlayers.DisplayMember = "Name";
            cmbPlayers.ValueMember = "PlayerID";
        }
        public DeletePlayer()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadPlayers();
            
        }
        

        

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(cmbPlayers.SelectedValue);
            int result = controllerObj.DeletePlayer(id);
            if(result==0) MessageBox.Show("Deletion failed!");
            else MessageBox.Show("Deletion successful!");
            LoadPlayers();
        }
    }
}
