namespace LAB2_PART1_DataBase
{
    public partial class LoginPage : Form
    {
        public LoginPage()
        {
            InitializeComponent();
        }


        private void LoginBtn_Click(object sender, EventArgs e)
        {
            bool entered = false;
            string user = UsernameTextbox.Text;
            string pass = PassTextbox.Text;
            if(user == "")
            {
                warning.Visible = true;
                entered = true;
            }
            else warning.Visible = false;
            if (pass == "")
            {
                entered = true;
                warning2.Visible = true;
                return;
            }
            else warning2.Visible = false;
            if (entered) return;
            if (pass != "123") { ErrorMsg.Visible = true; return; }
            else ErrorMsg.Visible = false;

            //open new formm//////////////////////////////////////////////////////////////////////
            Form2 form2 = new Form2(user);
            form2.Show();

        }

        private void ShowPassCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (PassTextbox.UseSystemPasswordChar) PassTextbox.UseSystemPasswordChar = false;
            else PassTextbox.UseSystemPasswordChar = true;
        }
    }
}
