namespace ChallengeGrp3
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
            Theme.Appliquer(this, Theme.Nuit, Theme.Creme);
            imageLogo.Image = Image.FromFile(Application.StartupPath + "\\logo.png");

            etiquetteBienvenue.Text = "Bonjour " + Session.Connecte.Nom;
            boutonStocks.Visible = Session.Connecte.EstChef();
            boutonLettres.Visible = Session.Connecte.EstPereNoel();
            boutonCatalogue.Visible = Session.Connecte.EstPereNoel();
            boutonLutins.Visible = Session.Connecte.EstPereNoel();
        }

        private void boutonTableau_Click(object sender, EventArgs e)
        {
            new TableauDeBordForm().ShowDialog();
        }

        private void boutonFabrications_Click(object sender, EventArgs e)
        {
            new FabricationForm().ShowDialog();
        }

        private void boutonStocks_Click(object sender, EventArgs e)
        {
            new StocksForm().ShowDialog();
        }

        private void boutonLettres_Click(object sender, EventArgs e)
        {
            new LettresForm().ShowDialog();
        }

        private void boutonCatalogue_Click(object sender, EventArgs e)
        {
            new Catalogue().ShowDialog();
        }

        private void boutonLutins_Click(object sender, EventArgs e)
        {
            new LutinsForm().ShowDialog();
        }

        private void boutonDeconnexion_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
    }
}
