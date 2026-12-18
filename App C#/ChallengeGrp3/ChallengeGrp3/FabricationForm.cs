using System.Data;
using MySql.Data.MySqlClient;

namespace ChallengeGrp3
{
    public partial class FabricationForm : Form
    {
        public FabricationForm()
        {
            InitializeComponent();
            Theme.Appliquer(this, Theme.Creme, Theme.Nuit);
            groupeLancer.Visible = Session.Connecte.EstChef();
        }

        private void FabricationForm_Load(object sender, EventArgs e)
        {
            AfficherEnCours();
            AfficherALancer();
        }

        private void AfficherEnCours()
        {
            string sql = "SELECT lettre_jouet.id, jouet.nom AS jouet, lettre_jouet.etat, utilisateur.nom AS lutin FROM lettre_jouet JOIN jouet ON jouet.id = lettre_jouet.id_jouet JOIN utilisateur ON utilisateur.id = lettre_jouet.id_lutin WHERE lettre_jouet.etat IN ('En fabrication', 'Fabriqué', 'Emballé', 'Dans le traîneau')";
            MySqlCommand cmd = new MySqlCommand();
            if (Session.Connecte.EstChef() == false)
            {
                sql = sql + " AND lettre_jouet.id_lutin = @lutin";
                cmd.Parameters.AddWithValue("@lutin", Session.Connecte.Id);
            }
            cmd.CommandText = sql;

            tableauEnCours.DataSource = ConnexionSql.Lire(cmd);
            tableauEnCours.Columns["id"].Visible = false;
        }

        private void AfficherALancer()
        {
            tableauALancer.DataSource = ConnexionSql.Lire("SELECT lettre_jouet.id, jouet.id AS id_jouet, jouet.nom AS jouet, categorie.id_atelier, atelier.nom AS atelier FROM lettre_jouet JOIN jouet ON jouet.id = lettre_jouet.id_jouet JOIN categorie ON categorie.id = jouet.id_categorie JOIN atelier ON atelier.id = categorie.id_atelier WHERE lettre_jouet.etat = 'Validé par le Père Noël'");
            tableauALancer.Columns["id"].Visible = false;
            tableauALancer.Columns["id_jouet"].Visible = false;
            tableauALancer.Columns["id_atelier"].Visible = false;
        }

        private void tableauALancer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            MySqlCommand req = new MySqlCommand("SELECT id, nom FROM utilisateur WHERE id_atelier = @atelier");
            req.Parameters.AddWithValue("@atelier", tableauALancer.CurrentRow.Cells["id_atelier"].Value);
            listeLutins.DataSource = ConnexionSql.Lire(req);
            listeLutins.DisplayMember = "nom";
            listeLutins.ValueMember = "id";
        }

        private void boutonLancer_Click(object sender, EventArgs e)
        {
            MySqlCommand lecture = new MySqlCommand("SELECT materiau.id, materiau.nom, materiau.stock, composition.quantite FROM composition JOIN materiau ON materiau.id = composition.id_materiau WHERE composition.id_jouet = @jouet");
            lecture.Parameters.AddWithValue("@jouet", tableauALancer.CurrentRow.Cells["id_jouet"].Value);
            DataTable materiaux = ConnexionSql.Lire(lecture);

            foreach (DataRow ligne in materiaux.Rows)
            {
                int stock = Convert.ToInt32(ligne["stock"]);
                int quantite = Convert.ToInt32(ligne["quantite"]);
                if (stock < quantite)
                {
                    MessageBox.Show("Pas assez de " + ligne["nom"] + " en stock.");
                    return;
                }
            }

            foreach (DataRow row in materiaux.Rows)
            {
                MySqlCommand retrait = new MySqlCommand("UPDATE materiau SET stock = stock - @quantite WHERE id = @id");
                retrait.Parameters.AddWithValue("@quantite", row["quantite"]);
                retrait.Parameters.AddWithValue("@id", row["id"]);
                ConnexionSql.Executer(retrait);
            }

            MySqlCommand lancement = new MySqlCommand("UPDATE lettre_jouet SET etat = 'En fabrication', id_lutin = @lutin WHERE id = @id");
            lancement.Parameters.AddWithValue("@lutin", listeLutins.SelectedValue);
            lancement.Parameters.AddWithValue("@id", tableauALancer.CurrentRow.Cells["id"].Value);
            ConnexionSql.Executer(lancement);

            AfficherALancer();
            AfficherEnCours();
        }

        private void boutonSuivant_Click(object sender, EventArgs e)
        {
            string etat = tableauEnCours.CurrentRow.Cells["etat"].Value.ToString();

            MySqlCommand commande = new MySqlCommand("UPDATE lettre_jouet SET etat = @etat WHERE id = @id");
            commande.Parameters.AddWithValue("@etat", Etats.Suivant(etat));
            commande.Parameters.AddWithValue("@id", tableauEnCours.CurrentRow.Cells["id"].Value);
            ConnexionSql.Executer(commande);

            AfficherEnCours();
        }
    }
}
