namespace ChallengeGrp3
{
    public partial class TableauDeBordForm : Form
    {
        public TableauDeBordForm()
        {
            InitializeComponent();
            Theme.Appliquer(this, Theme.Creme, Theme.Nuit);
        }

        private void TableauDeBordForm_Load(object sender, EventArgs e)
        {
            etiquetteLettresRecues.Text = "Lettres reçues : " + ConnexionSql.Compter("SELECT COUNT(*) FROM lettre WHERE envoyee = 1");
            etiquetteLettresATraiter.Text = "Lettres à traiter : " + ConnexionSql.Compter("SELECT COUNT(DISTINCT lettre.id) FROM lettre JOIN lettre_jouet ON lettre_jouet.id_lettre = lettre.id WHERE lettre.envoyee = 1 AND lettre_jouet.etat = 'Lettre reçue'");
            etiquetteAFabriquer.Text = "Jouets à fabriquer : " + ConnexionSql.Compter("SELECT COUNT(*) FROM lettre_jouet WHERE etat = 'Validé par le Père Noël'");
            etiquetteAEmballer.Text = "Jouets à emballer : " + ConnexionSql.Compter("SELECT COUNT(*) FROM lettre_jouet WHERE etat = 'Fabriqué'");
            etiquettePrets.Text = "Prêts pour la distribution : " + ConnexionSql.Compter("SELECT COUNT(*) FROM lettre_jouet WHERE etat = 'Emballé'");

            tableauMateriaux.DataSource = Materiau.Tous();
            tableauMateriaux.Columns["Id"].Visible = false;
        }

        private void tableauMateriaux_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow ligne in tableauMateriaux.Rows)
            {
                Materiau materiau = (Materiau)ligne.DataBoundItem;
                if (materiau.EstEnAlerte())
                {
                    ligne.DefaultCellStyle.BackColor = Theme.Alerte;
                }
            }
        }
    }
}
