using System.Data;
using MySql.Data.MySqlClient;

namespace ChallengeGrp3
{
    public partial class ConnexionForm : Form
    {
        public ConnexionForm()
        {
            InitializeComponent();
            Theme.Appliquer(this, Theme.Nuit, Theme.Creme);
            imageLogo.Image = Image.FromFile(Application.StartupPath + "\\logo.png");
        }

        private void boutonConnexion_Click(object sender, EventArgs e)
        {
            MySqlCommand commande = new MySqlCommand("SELECT id, login, nom, role, IFNULL(id_atelier, 0) AS id_atelier FROM utilisateur WHERE login = @login AND mot_de_passe = SHA2(@mdp, 256)");
            commande.Parameters.AddWithValue("@login", champLogin.Text);
            commande.Parameters.AddWithValue("@mdp", champMotDePasse.Text);
            DataTable dt = ConnexionSql.Lire(commande);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Identifiant ou mot de passe incorrect.");
                return;
            }

            DataRow ligne = dt.Rows[0];
            Session.Connecte = new Utilisateur(
                Convert.ToInt32(ligne["id"]),
                ligne["login"].ToString(),
                ligne["nom"].ToString(),
                ligne["role"].ToString(),
                Convert.ToInt32(ligne["id_atelier"]));

            DialogResult = DialogResult.OK;
        }
    }
}
