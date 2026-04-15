using ClasseBibliotheque.Modele;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ClasseBibliotheque.DAO
{
    public class AbonneDao : Dao<Abonnes>
    {
        public AbonneDao(MySqlConnection connection) :
            base(connection)
        {

        }
        public override int Add(Abonnes abonnes)
        {
            try
            {
                var sql = $"INSERT INTO abonnes (nom, prenom, telephone, adresse, date_naissance, " +
                    $"email) VALUES ('{abonnes.Nom}', '{abonnes.Prenom}', '{abonnes.Tel}', " +
                    $"'{abonnes.Adresse}', '{abonnes.Date_Naissance:yyyy-MM-dd}','{abonnes.Email}');";
                Requete.CommandText = sql;
                var feed = Requete.ExecuteNonQuery();
                if (feed > 0)
                    return 1;
                else
                    return 0;
            }
            catch (Exception)
            {
                return -1;
            }

        }
        public override int Update(Abonnes abonnes)
        {
            try
            {
                var sql = $"UPDATE abonnes SET nom = '{abonnes.Nom}', prenom = '{abonnes.Prenom}' , telephone = '{abonnes.Tel}' , adresse ='{abonnes.Adresse}' , " +
                    $"date_naissance = '{abonnes.Date_Naissance:yyyy-MM-dd}' ,email = '{abonnes.Email}'  WHERE id_abonne = {abonnes.Id_abonnes};";

                Requete.CommandText = sql;
                var feed = Requete.ExecuteNonQuery();

                return feed > 0 ? 1 : 0;
            }
            catch (Exception)
            {
                return -1;
            }

        }
        public override int Delete(Abonnes abonnes)
        {
            try
            {
                var sql = $"DELETE FROM abonnes WHERE id_abonne = {abonnes.Id_abonnes};";

                Requete.CommandText = sql;
                var feed = Requete.ExecuteNonQuery();
                return feed > 0 ? 1 : 0;
            }
            catch (Exception)
            {
                return -1;
            }
        }
        public override int Count()
        {
            int count = 0;
            var sql = "SELECT COUNT(*) FROM abonnes;";
            Requete.CommandText = sql;
            count = Convert.ToInt32(Requete.ExecuteScalar());
            return count;
        }
        public override Abonnes Get(object id)
        {
            try
            {
                Abonnes abonnes = new Abonnes();

                var sql = $"SELECT * FROM abonnes WHERE id_abonne = {id};";
                Requete.CommandText = sql;

                while (Reader.Read())
                {
                    abonnes.Id_abonnes = int.Parse(Reader["id_abonne"].ToString());
                    abonnes.Nom = Reader["nom"].ToString();
                    abonnes.Prenom = Reader["prenom"].ToString();
                    abonnes.Tel = Reader["telephone"].ToString();
                    abonnes.Adresse = Reader["adresse"].ToString();
                    abonnes.Date_Naissance = DateTime.Parse(Reader["date_naissance"].ToString());
                    abonnes.Date_Inscription = DateTime.Parse(Reader["date_inscription"].ToString());
                    abonnes.Etat = (Abonnes.StatutAbonne)Enum.Parse(typeof(Abonnes.StatutAbonne), Reader.GetString("statuts"));
                    abonnes.Email = Reader["email"].ToString();
                    break;
                }
                Reader.Close();

                return abonnes;

            }
            catch (Exception wa)
            {
                Console.WriteLine("Une erreur est survenue : " + wa.Message);
                return null;

            }

        }
        public Abonnes GetByNom(String nom)
        {
            try
            {
                Abonnes abonnes = new Abonnes();

                var sql = $"SELECT * FROM abonnes WHERE nom = '{nom}';";

                Requete.CommandText = sql;

                while (Reader.Read())
                {
                    abonnes.Id_abonnes = int.Parse(Reader["id_abonne"].ToString());
                    abonnes.Nom = Reader["nom"].ToString();
                    abonnes.Prenom = Reader["prenom"].ToString();
                    abonnes.Tel = Reader["telephone"].ToString();
                    abonnes.Adresse = Reader["adresse"].ToString();
                    abonnes.Date_Naissance = DateTime.Parse(Reader["date_naissance"].ToString());
                    abonnes.Date_Inscription = DateTime.Parse(Reader["date_inscription"].ToString());
                    abonnes.Etat = (Abonnes.StatutAbonne)Enum.Parse(typeof(Abonnes.StatutAbonne), Reader.GetString("statuts"));
                    abonnes.Email = Reader["email"].ToString();

                    break;
                }
                Reader.Close();

                return abonnes;

            }
            catch (Exception wa)
            {
                Console.WriteLine("Une erreur est survenue : " + wa.Message);
                return null;

            }

        }
        public Abonnes GetByDateCreation(object date_creation)
        {
            try
            {
                Abonnes abonnes = new Abonnes();

                var sql = $"SELECT * FROM abonnes WHERE = '{date_creation:yyyy-MM-dd}';";

                Requete.CommandText = sql;

                while (Reader.Read())
                {
                    abonnes.Id_abonnes = int.Parse(Reader["id_abonne"].ToString());
                    abonnes.Nom = Reader["nom"].ToString();
                    abonnes.Prenom = Reader["prenom"].ToString();
                    abonnes.Tel = Reader["telephone"].ToString();
                    abonnes.Adresse = Reader["adresse"].ToString();
                    abonnes.Date_Naissance = DateTime.Parse(Reader["date_naissance"].ToString());
                    abonnes.Date_Inscription = DateTime.Parse(Reader["date_inscription"].ToString());
                    abonnes.Etat = (Abonnes.StatutAbonne)Enum.Parse(typeof(Abonnes.StatutAbonne), Reader.GetString("statuts"));
                    abonnes.Email = Reader["email"].ToString();
                    break;
                }
                Reader.Close();

                return abonnes;

            }
            catch (Exception wa)
            {
                Console.WriteLine("Une erreur est survenue : " + wa.Message);
                return null;

            }

        }
        public override List<Abonnes> GetAll()
        {
            try
            {
                List<Abonnes> abonness = new List<Abonnes>();

                var sql = "SELECT * FROM abonnes;";
                Requete.CommandText = sql;
                Reader = Requete.ExecuteReader();

                while (Reader.Read())
                {
                    var abonnes = new Abonnes();
                    abonnes.Id_abonnes = int.Parse(Reader["id_abonne"].ToString());
                    abonnes.Nom = Reader["nom"].ToString();
                    abonnes.Prenom = Reader["prenom"].ToString();
                    abonnes.Tel = Reader["telephone"].ToString();
                    abonnes.Adresse = Reader["adresse"].ToString();
                    abonnes.Date_Naissance = DateTime.Parse(Reader["date_naissance"].ToString());
                    abonnes.Date_Inscription = DateTime.Parse(Reader["date_inscription"].ToString());
                    abonnes.Etat = (Abonnes.StatutAbonne)Enum.Parse(typeof(Abonnes.StatutAbonne), Reader.GetString("statuts"));
                    abonnes.Email = Reader["email"].ToString();
                    abonness.Add(abonnes);
                }

                Reader.Close();

                return abonness;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Une erreur est survenue : " + ex.Message);
                return null;
            }

        }
    }
}
