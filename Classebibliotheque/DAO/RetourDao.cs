using ClasseBibliotheque.Modele;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ClasseBibliotheque.DAO
{
    public class RetourDao : Dao<Retour>
    {
        public RetourDao(MySqlConnection connection) :
            base(connection)
        {

        }
        public override int Add(Retour retour)
        {
            try
            {
                var sql = $"INSERT INTO retour (id_emprunt)" +
                    $" VALUES ('{retour.Emprunt.Id_emprunt}');";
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
        public override int Update(Retour retour)
        {
            try
            {
                var sql = $"UPDATE retour SET etat_livre = '{retour.Etat}' WHERE id_retour = {retour.Id_retour};";

                Requete.CommandText = sql;
                var feed = Requete.ExecuteNonQuery();

                return feed > 0 ? 1 : 0;
            }
            catch (Exception)
            {
                return -1;
            }

        }
        public override int Delete(Retour retour)
        {
            try
            {
                var sql = $"DELETE FROM retour WHERE id_retour = {retour.Id_retour};";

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
            var sql = "SELECT COUNT(*) FROM retour;";
            Requete.CommandText = sql;
            count = Convert.ToInt32(Requete.ExecuteScalar());
            return count;
        }
        public override Retour Get(object id)
        {
            try
            {
                Retour retour = new Retour();

                var sql = $"SELECT * FROM retour WHERE id_retour = {id};";
                Requete.CommandText = sql;

                while (Reader.Read())
                {

                    retour.Id_retour = int.Parse(Reader["id_retour"].ToString());
                    retour.Date_retour = DateTime.Parse(Reader["date_retour"].ToString());
                    retour.Etat = (Retour.EtatLivre)Enum.Parse(typeof(Retour.EtatLivre), Reader.GetString("etat_livre"));

                    break;
                }
                Reader.Close();

                return retour;

            }
            catch (Exception wa)
            {
                Console.WriteLine("Une erreur est survenue : " + wa.Message);
                return null;

            }

        }

        public override List<Retour> GetAll()
        {
            try
            {
                List<Retour> retours = new List<Retour>();

                var sql = "SELECT * FROM retour;";
                Requete.CommandText = sql;
                Reader = Requete.ExecuteReader();

                while (Reader.Read())
                {
                    var retour = new Retour();
                    retour.Id_retour = int.Parse(Reader["id_retour"].ToString());
                    retour.Date_retour = DateTime.Parse(Reader["date_retour"].ToString());
                    retour.Etat = (Retour.EtatLivre)Enum.Parse(typeof(Retour.EtatLivre), Reader.GetString("etat_livre"));
                    retours.Add(retour);

                }

                Reader.Close();

                return retours;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Une erreur est survenue : " + ex.Message);
                return null;
            }

        }
    }
}
