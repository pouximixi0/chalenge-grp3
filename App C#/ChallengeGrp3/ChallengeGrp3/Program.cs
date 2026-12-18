namespace ChallengeGrp3
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.ThreadException += AfficherErreur;

            ConnexionForm connexion = new ConnexionForm();
            if (connexion.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MenuForm());
            }
        }

        static void AfficherErreur(object sender, ThreadExceptionEventArgs e)
        {
            MessageBox.Show("Erreur : " + e.Exception.Message);
        }
    }
}
