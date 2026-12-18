using System.Data;
using MySql.Data.MySqlClient;

namespace ChallengeGrp3
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Nom { get; set; }
        public string Role { get; set; }
        public int IdAtelier { get; set; }

        public Utilisateur(int id, string login, string nom, string role, int idAtelier)
        {
            Id = id;
            Login = login;
            Nom = nom;
            Role = role;
            IdAtelier = idAtelier;
        }

        public bool EstChef()
        {
            return Role == "chef" || Role == "pere_noel";
        }

        public bool EstPereNoel()
        {
            return Role == "pere_noel";
        }
    }

    public static class Session
    {
        public static Utilisateur Connecte;
    }

    public class Jouet
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public int IdCategorie { get; set; }
        public string TrancheAge { get; set; }

        public Jouet(int id, string nom, string description, string image, int idCategorie, string trancheAge)
        {
            Id = id;
            Nom = nom;
            Description = description;
            Image = image;
            IdCategorie = idCategorie;
            TrancheAge = trancheAge;
        }
    }

    public class Materiau
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Unite { get; set; }
        public int Stock { get; set; }
        public int SeuilMin { get; set; }

        public Materiau(int id, string nom, string unite, int stock, int seuilMin)
        {
            Id = id;
            Nom = nom;
            Unite = unite;
            Stock = stock;
            SeuilMin = seuilMin;
        }

        public bool EstEnAlerte()
        {
            return Stock < SeuilMin;
        }

        public static List<Materiau> Tous()
        {
            List<Materiau> liste = new List<Materiau>();
            DataTable table = ConnexionSql.Lire("SELECT * FROM materiau ORDER BY nom");
            foreach (DataRow ligne in table.Rows)
            {
                liste.Add(new Materiau(
                    Convert.ToInt32(ligne["id"]),
                    ligne["nom"].ToString(),
                    ligne["unite"].ToString(),
                    Convert.ToInt32(ligne["stock"]),
                    Convert.ToInt32(ligne["seuil_min"])));
            }
            return liste;
        }
    }

    public static class Etats
    {
        public static string[] Liste = { "Lettre reçue", "Validé par le Père Noël", "En fabrication", "Fabriqué", "Emballé", "Dans le traîneau", "Distribué" };

        public static string Suivant(string etat)
        {
            for (int i = 0; i < Liste.Length - 1; i++)
            {
                if (Liste[i] == etat)
                {
                    return Liste[i + 1];
                }
            }
            return etat;
        }
    }

    public static class ConnexionSql
    {
        private const string ChaineConnexion = "Server=localhost;Port=3306;Database=sdwdytnqbt_noel;Uid=root;Pwd=;";

        public static MySqlConnection Creer()
        {
            return new MySqlConnection(ChaineConnexion);
        }

        public static DataTable Lire(MySqlCommand commande)
        {
            DataTable table = new DataTable();
            using (MySqlConnection connexion = Creer())
            {
                commande.Connection = connexion;
                MySqlDataAdapter adaptateur = new MySqlDataAdapter(commande);
                adaptateur.Fill(table);
            }
            return table;
        }

        public static DataTable Lire(string sql)
        {
            return Lire(new MySqlCommand(sql));
        }

        public static void Executer(MySqlCommand commande)
        {
            using (MySqlConnection connexion = Creer())
            {
                connexion.Open();
                commande.Connection = connexion;
                commande.ExecuteNonQuery();
            }
        }

        public static int Compter(string sql)
        {
            using (MySqlConnection connexion = Creer())
            {
                connexion.Open();
                MySqlCommand commande = new MySqlCommand(sql, connexion);
                return Convert.ToInt32(commande.ExecuteScalar());
            }
        }
    }
}
