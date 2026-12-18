using System.Data;
using MySql.Data.MySqlClient;

namespace ChallengeGrp3
{
    public partial class Catalogue : Form
    {
        public Catalogue()
        {
            InitializeComponent();
            Theme.Appliquer(this, Theme.Creme, Theme.Nuit);
        }

        private void Catalogue_Load(object sender, EventArgs e)
        {
            listeCategories.DataSource = ConnexionSql.Lire("SELECT id, nom FROM categorie ORDER BY nom");
            listeCategories.DisplayMember = "nom";
            listeCategories.ValueMember = "id";

            listeTranches.Items.Add("0-2");
            listeTranches.Items.Add("3-5");
            listeTranches.Items.Add("6-8");
            listeTranches.Items.Add("9-12");
            listeTranches.Items.Add("12+");
            listeTranches.SelectedIndex = 0;

            AfficherJouets();
        }

        private void AfficherJouets()
        {
            List<Jouet> jouets = new List<Jouet>();
            DataTable dt = ConnexionSql.Lire("SELECT * FROM jouet ORDER BY nom");
            foreach (DataRow row in dt.Rows)
            {
                jouets.Add(new Jouet(
                    Convert.ToInt32(row["id"]),
                    row["nom"].ToString(),
                    row["description"].ToString(),
                    row["image"].ToString(),
                    Convert.ToInt32(row["id_categorie"]),
                    row["tranche_age"].ToString()));
            }

            tableauJouets.DataSource = jouets;
            tableauJouets.Columns["Id"].Visible = false;
            tableauJouets.Columns["IdCategorie"].Visible = false;
        }

        private void tableauJouets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Jouet jouet = (Jouet)tableauJouets.CurrentRow.DataBoundItem;
            champNom.Text = jouet.Nom;
            champDescription.Text = jouet.Description;
            champImage.Text = jouet.Image;
            listeCategories.SelectedValue = jouet.IdCategorie;
            listeTranches.SelectedItem = jouet.TrancheAge;
        }

        private void boutonAjouter_Click(object sender, EventArgs e)
        {
            MySqlCommand commande = new MySqlCommand("INSERT INTO jouet (nom, description, image, id_categorie, tranche_age) VALUES (@nom, @description, @image, @categorie, @tranche)");
            commande.Parameters.AddWithValue("@nom", champNom.Text);
            commande.Parameters.AddWithValue("@description", champDescription.Text);
            commande.Parameters.AddWithValue("@image", champImage.Text);
            commande.Parameters.AddWithValue("@categorie", listeCategories.SelectedValue);
            commande.Parameters.AddWithValue("@tranche", listeTranches.SelectedItem);
            ConnexionSql.Executer(commande);

            MessageBox.Show("Jouet ajouté !");
            AfficherJouets();
        }

        private void boutonModifier_Click(object sender, EventArgs e)
        {
            Jouet jouet = (Jouet)tableauJouets.CurrentRow.DataBoundItem;

            MySqlCommand commande = new MySqlCommand("UPDATE jouet SET nom = @nom, description = @description, image = @image, id_categorie = @categorie, tranche_age = @tranche WHERE id = @id");
            commande.Parameters.AddWithValue("@nom", champNom.Text);
            commande.Parameters.AddWithValue("@description", champDescription.Text);
            commande.Parameters.AddWithValue("@image", champImage.Text);
            commande.Parameters.AddWithValue("@categorie", listeCategories.SelectedValue);
            commande.Parameters.AddWithValue("@tranche", listeTranches.SelectedItem);
            commande.Parameters.AddWithValue("@id", jouet.Id);
            ConnexionSql.Executer(commande);

            MessageBox.Show("Jouet modifié !");
            AfficherJouets();
        }

        private void boutonSupprimer_Click(object sender, EventArgs e)
        {
            Jouet jouet = (Jouet)tableauJouets.CurrentRow.DataBoundItem;

            MySqlCommand commande = new MySqlCommand("DELETE FROM jouet WHERE id = @id");
            commande.Parameters.AddWithValue("@id", jouet.Id);
            ConnexionSql.Executer(commande);

            MessageBox.Show("Jouet supprimé !");
            AfficherJouets();
        }

        private void boutonComposition_Click(object sender, EventArgs e)
        {
            Jouet jouet = (Jouet)tableauJouets.CurrentRow.DataBoundItem;
            new CompositionForm(jouet).ShowDialog();
        }
    }
}
