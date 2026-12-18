using MySql.Data.MySqlClient;

namespace ChallengeGrp3
{
    public partial class LettresForm : Form
    {
        private int idLettre = 0;

        public LettresForm()
        {
            InitializeComponent();
            Theme.Appliquer(this, Theme.Creme, Theme.Nuit);
        }

        private void LettresForm_Load(object sender, EventArgs e)
        {
            AfficherLettres();
        }

        private void AfficherLettres()
        {
            tableauLettres.DataSource = ConnexionSql.Lire("SELECT lettre.id, enfant.prenom, enfant.nom, enfant.sage, lettre.date_envoi, lettre.message FROM lettre JOIN enfant ON enfant.id = lettre.id_enfant WHERE lettre.envoyee = 1 AND lettre.id IN (SELECT id_lettre FROM lettre_jouet WHERE etat = 'Lettre reçue')");
            tableauLettres.Columns["id"].Visible = false;
            tableauLettres.Columns["message"].Visible = false;
        }

        private void tableauLettres_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            idLettre = Convert.ToInt32(tableauLettres.CurrentRow.Cells["id"].Value);
            champMessage.Text = tableauLettres.CurrentRow.Cells["message"].Value.ToString();
            AfficherJouets();
        }

        private void AfficherJouets()
        {
            MySqlCommand cmd = new MySqlCommand("SELECT lettre_jouet.id, lettre_jouet.rang, jouet.nom, lettre_jouet.etat FROM lettre_jouet JOIN jouet ON jouet.id = lettre_jouet.id_jouet WHERE lettre_jouet.id_lettre = @lettre ORDER BY lettre_jouet.rang");
            cmd.Parameters.AddWithValue("@lettre", idLettre);
            tableauJouets.DataSource = ConnexionSql.Lire(cmd);
            tableauJouets.Columns["id"].Visible = false;
        }

        private void ChangerUnJouet(string etat)
        {
            MySqlCommand commande = new MySqlCommand("UPDATE lettre_jouet SET etat = @etat WHERE id = @id");
            commande.Parameters.AddWithValue("@etat", etat);
            commande.Parameters.AddWithValue("@id", tableauJouets.CurrentRow.Cells["id"].Value);
            ConnexionSql.Executer(commande);
            AfficherJouets();
        }

        private void ChangerToutLaLettre(string etat)
        {
            MySqlCommand commande = new MySqlCommand("UPDATE lettre_jouet SET etat = @etat WHERE id_lettre = @lettre");
            commande.Parameters.AddWithValue("@etat", etat);
            commande.Parameters.AddWithValue("@lettre", idLettre);
            ConnexionSql.Executer(commande);
            AfficherJouets();
        }

        private void boutonAccepter_Click(object sender, EventArgs e)
        {
            ChangerUnJouet("Validé par le Père Noël");
        }

        private void boutonRefuser_Click(object sender, EventArgs e)
        {
            ChangerUnJouet("Refusé par le Père Noël");
        }

        private void boutonToutAccepter_Click(object sender, EventArgs e)
        {
            ChangerToutLaLettre("Validé par le Père Noël");
        }

        private void boutonToutRefuser_Click(object sender, EventArgs e)
        {
            ChangerToutLaLettre("Refusé par le Père Noël");
        }

        private void boutonActualiser_Click(object sender, EventArgs e)
        {
            AfficherLettres();
        }
    }
}
