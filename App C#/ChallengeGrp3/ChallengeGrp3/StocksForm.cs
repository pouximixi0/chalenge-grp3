using MySql.Data.MySqlClient;

namespace ChallengeGrp3
{
    public partial class StocksForm : Form
    {
        public StocksForm()
        {
            InitializeComponent();
            Theme.Appliquer(this, Theme.Creme, Theme.Nuit);
        }

        private void StocksForm_Load(object sender, EventArgs e)
        {
            AfficherStocks();
        }

        private void AfficherStocks()
        {
            tableauStocks.DataSource = Materiau.Tous();
            tableauStocks.Columns["Id"].Visible = false;
        }

        private void tableauStocks_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow ligne in tableauStocks.Rows)
            {
                Materiau materiau = (Materiau)ligne.DataBoundItem;
                if (materiau.EstEnAlerte())
                {
                    ligne.DefaultCellStyle.BackColor = Theme.Alerte;
                }
            }
        }

        private void boutonReapprovisionner_Click(object sender, EventArgs e)
        {
            Materiau materiau = (Materiau)tableauStocks.CurrentRow.DataBoundItem;

            MySqlCommand req = new MySqlCommand("UPDATE materiau SET stock = stock + @ajout WHERE id = @id");
            req.Parameters.AddWithValue("@ajout", (int)champQuantite.Value);
            req.Parameters.AddWithValue("@id", materiau.Id);
            ConnexionSql.Executer(req);

            AfficherStocks();
        }
    }
}
