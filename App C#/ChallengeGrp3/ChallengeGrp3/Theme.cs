namespace ChallengeGrp3
{
    public static class Theme
    {
        public static Color Nuit = Color.FromArgb(20, 27, 36);
        public static Color Creme = Color.FromArgb(247, 242, 232);
        public static Color Or = Color.FromArgb(233, 185, 73);
        public static Color Rouge = Color.FromArgb(200, 16, 46);
        public static Color Alerte = Color.FromArgb(246, 201, 207);

        public static void Appliquer(Form form, Color fond, Color texte)
        {
            form.BackColor = fond;
            form.ForeColor = texte;
            form.Icon = new Icon(Application.StartupPath + "\\favicon.ico");

            foreach (Control controle in form.Controls)
            {
                Styliser(controle);

                if (controle is GroupBox || controle is FlowLayoutPanel)
                {
                    foreach (Control c in controle.Controls)
                    {
                        Styliser(c);
                    }
                }
            }
        }

        private static void Styliser(Control controle)
        {
            if (controle is Button)
            {
                Button bouton = (Button)controle;
                bouton.FlatStyle = FlatStyle.Flat;
                bouton.FlatAppearance.BorderSize = 0;
                bouton.BackColor = Rouge;
                bouton.ForeColor = Color.White;
            }

            if (controle is DataGridView)
            {
                DataGridView grille = (DataGridView)controle;
                grille.BackgroundColor = Color.White;
                grille.EnableHeadersVisualStyles = false;
                grille.ColumnHeadersDefaultCellStyle.BackColor = Nuit;
                grille.ColumnHeadersDefaultCellStyle.ForeColor = Creme;
                grille.DefaultCellStyle.SelectionBackColor = Or;
                grille.DefaultCellStyle.SelectionForeColor = Nuit;
            }
        }
    }
}
