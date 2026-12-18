using MySql.Data.MySqlClient;

namespace ChallengeGrp3
{
    public partial class LutinsForm : Form
    {
        public LutinsForm()
        {
            InitializeComponent();
            Theme.Appliquer(this, Theme.Creme, Theme.Nuit);
        }

        private void LutinsForm_Load(object sender, EventArgs e)
        {
            listeRoles.Items.Add("lutin");
            listeRoles.Items.Add("chef");
            listeRoles.Items.Add("pere_noel");
            listeRoles.SelectedIndex = 0;

            listeAteliers.DataSource = ConnexionSql.Lire("SELECT id, nom FROM atelier");
            listeAteliers.DisplayMember = "nom";
            listeAteliers.ValueMember = "id";

            AfficherComptes();
        }

        private void AfficherComptes()
        {
            tableauComptes.DataSource = ConnexionSql.Lire("SELECT utilisateur.id, utilisateur.login, utilisateur.nom, utilisateur.role, atelier.nom AS atelier FROM utilisateur LEFT JOIN atelier ON atelier.id = utilisateur.id_atelier");
            tableauComptes.Columns["id"].Visible = false;
        }

        private void tableauComptes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            champLogin.Text = tableauComptes.CurrentRow.Cells["login"].Value.ToString();
            champNom.Text = tableauComptes.CurrentRow.Cells["nom"].Value.ToString();
            listeRoles.SelectedItem = tableauComptes.CurrentRow.Cells["role"].Value.ToString();
        }

        private void boutonAjouter_Click(object sender, EventArgs e)
        {
            MySqlCommand commande = new MySqlCommand("INSERT INTO utilisateur (login, nom, mot_de_passe, role, id_atelier) VALUES (@login, @nom, SHA2(@mdp, 256), @role, @atelier)");
            commande.Parameters.AddWithValue("@login", champLogin.Text);
            commande.Parameters.AddWithValue("@nom", champNom.Text);
            commande.Parameters.AddWithValue("@mdp", champMotDePasse.Text);
            commande.Parameters.AddWithValue("@role", listeRoles.SelectedItem);
            commande.Parameters.AddWithValue("@atelier", listeAteliers.SelectedValue);
            ConnexionSql.Executer(commande);

            MessageBox.Show("Compte ajouté !");
            AfficherComptes();
        }

        private void boutonModifier_Click(object sender, EventArgs e)
        {
            MySqlCommand commande = new MySqlCommand("UPDATE utilisateur SET login = @login, nom = @nom, role = @role, id_atelier = @atelier WHERE id = @id");
            commande.Parameters.AddWithValue("@login", champLogin.Text);
            commande.Parameters.AddWithValue("@nom", champNom.Text);
            commande.Parameters.AddWithValue("@role", listeRoles.SelectedItem);
            commande.Parameters.AddWithValue("@atelier", listeAteliers.SelectedValue);
            commande.Parameters.AddWithValue("@id", tableauComptes.CurrentRow.Cells["id"].Value);
            ConnexionSql.Executer(commande);

            MessageBox.Show("Compte modifié !");
            AfficherComptes();
        }

        private void boutonSupprimer_Click(object sender, EventArgs e)
        {
            MySqlCommand req = new MySqlCommand("DELETE FROM utilisateur WHERE id = @id");
            req.Parameters.AddWithValue("@id", tableauComptes.CurrentRow.Cells["id"].Value);
            ConnexionSql.Executer(req);

            AfficherComptes();
        }
    }
}
