using MySql.Data.MySqlClient;

namespace ChallengeGrp3
{
    public partial class CompositionForm : Form
    {
        private Jouet jouet;

        public CompositionForm(Jouet jouet)
        {
            InitializeComponent();
            Theme.Appliquer(this, Theme.Creme, Theme.Nuit);
            this.jouet = jouet;
        }

        private void CompositionForm_Load(object sender, EventArgs e)
        {
            etiquetteJouet.Text = "Matériaux pour : " + jouet.Nom;

            listeMateriaux.DataSource = ConnexionSql.Lire("SELECT id, nom FROM materiau ORDER BY nom");
            listeMateriaux.DisplayMember = "nom";
            listeMateriaux.ValueMember = "id";

            AfficherComposition();
        }

        private void AfficherComposition()
        {
            MySqlCommand commande = new MySqlCommand("SELECT materiau.id, materiau.nom, composition.quantite, materiau.unite FROM composition JOIN materiau ON materiau.id = composition.id_materiau WHERE composition.id_jouet = @jouet ORDER BY materiau.nom");
            commande.Parameters.AddWithValue("@jouet", jouet.Id);
            tableauComposition.DataSource = ConnexionSql.Lire(commande);
            tableauComposition.Columns["id"].Visible = false;
        }

        private void boutonAjouter_Click(object sender, EventArgs e)
        {
            MySqlCommand suppression = new MySqlCommand("DELETE FROM composition WHERE id_jouet = @jouet AND id_materiau = @materiau");
            suppression.Parameters.AddWithValue("@jouet", jouet.Id);
            suppression.Parameters.AddWithValue("@materiau", listeMateriaux.SelectedValue);
            ConnexionSql.Executer(suppression);

            MySqlCommand ajout = new MySqlCommand("INSERT INTO composition (id_jouet, id_materiau, quantite) VALUES (@jouet, @materiau, @quantite)");
            ajout.Parameters.AddWithValue("@jouet", jouet.Id);
            ajout.Parameters.AddWithValue("@materiau", listeMateriaux.SelectedValue);
            ajout.Parameters.AddWithValue("@quantite", (int)champQuantite.Value);
            ConnexionSql.Executer(ajout);

            AfficherComposition();
        }

        private void boutonRetirer_Click(object sender, EventArgs e)
        {
            MySqlCommand cmd = new MySqlCommand("DELETE FROM composition WHERE id_jouet = @jouet AND id_materiau = @materiau");
            cmd.Parameters.AddWithValue("@jouet", jouet.Id);
            cmd.Parameters.AddWithValue("@materiau", tableauComposition.CurrentRow.Cells["id"].Value);
            ConnexionSql.Executer(cmd);

            AfficherComposition();
        }
    }
}
