using ClasseBibliotheque.Modele;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ClasseBibliotheque.DAO
{
    public class EmpruntDao : Dao<Emprunt>
    {
        public EmpruntDao(MySqlConnection connection) :
            base(connection)
        {

        }
        public override int Add(Emprunt emprunt)
        {
            try
            {
                var sql = $"INSERT INTO emprunts (id_livre, id_abonne, date_retour ) " +
                    $"VALUES ('{emprunt.Livre.Id_livre}','{emprunt.Abonnes.Id_abonnes}', '{emprunt.Date_retour}')";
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
        public override int Update(Emprunt emprunt)
        {
            try
            {
                var sql = $"UPDATE emprunts SET date_retour = '{emprunt.Date_retour}', statuts = '{emprunt.Statut}'  WHERE id_emprunt = {emprunt.Id_emprunt};";

                Requete.CommandText = sql;
                var feed = Requete.ExecuteNonQuery();

                return feed > 0 ? 1 : 0;
            }
            catch (Exception)
            {
                return -1;
            }

        }
        public override int Delete(Emprunt emprunt)
        {
            try
            {
                var sql = $"DELETE FROM emprunts WHERE id_emprunt = {emprunt.Id_emprunt};";

                Requete.CommandText = sql;
                var feed = Requete.ExecuteNonQuery();
                return feed > 0 ? 1 : 0;
            }
            catch (Exception)
            {
                return -1;
            }
        }
        // Elle retourne le nombre de lignes se trouvant
        // dans la table phase (dans le cas d'espece)
        public override int Count()
        {
            int count = 0;
            // Lire dans la base puis modifier count
            var sql = "SELECT COUNT(*) FROM emprunts;";
            Requete.CommandText = sql;
            // ExecuteScalar retourne un object → on le convertit en int
            count = Convert.ToInt32(Requete.ExecuteScalar());

            return count;
            // count;
        }
        public override Emprunt Get(object id)
        {
            try
            {
                Emprunt emprunt = new Emprunt();

                var sql = $"SELECT * FROM emprunts WHERE id_emprunt = {id};";
                Requete.CommandText = sql;

                while (Reader.Read())
                {

                    emprunt.Id_emprunt = int.Parse(Reader["id_emprunt"].ToString());
                    emprunt.Date_retour = DateTime.Parse(Reader["date_retour"].ToString());
                    emprunt.Date_emprunt = DateTime.Parse(Reader["date_emprunt"].ToString());
                     
                    break;
                }
                Reader.Close();

                return emprunt;

            }
            catch (Exception wa)
            {
                Console.WriteLine("Une erreur est survenue : " + wa.Message);
                return null;

            }

        }
        
        public override List<Emprunt> GetAll()
        {
            try
            {
                List<Emprunt> emprunts = new List<Emprunt>();

                var sql = "SELECT * FROM emprunts;";
                Requete.CommandText = sql;
                Reader = Requete.ExecuteReader();

                while (Reader.Read())
                {
                    var emprunt = new Emprunt();
                    //pool.Id = reader.GetInt32("id");
                    emprunt.Id_emprunt = int.Parse(Reader["id_emprunt"].ToString());
                    //pool.Id = Convert.ToInt32(reader["id"]);
                    emprunt.Date_retour = DateTime.Parse(Reader["date_retour"].ToString());
                    emprunt.Date_emprunt = DateTime.Parse(Reader["date_emprunt"].ToString());
                    emprunts.Add(emprunt);
                   
                }

                Reader.Close();

                return emprunts;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Une erreur est survenue : " + ex.Message);
                return null;
            }

        }
    }
}
