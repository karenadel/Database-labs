namespace Lab5DB
{
    public partial class Functionallities : Form
    {
        public Functionallities()
        {
            InitializeComponent();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            DeletePlayer deletePlayer = new DeletePlayer();
            deletePlayer.Show();
        }
        private void btnAddMatch_Click(object sender, EventArgs e)
        {
            AddMatch addMatch = new AddMatch();
            addMatch.Show();
        }
        private void btnRanksScore_Click(object sender, EventArgs e)
        {
            RanksScore ranksScore = new RanksScore();
            ranksScore.Show();
        }

    }
}
