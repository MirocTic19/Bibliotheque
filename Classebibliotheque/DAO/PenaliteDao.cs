using ClasseBibliotheque.Modele;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ClasseBibliotheque.DAO
{
    public class PenaliteDao : Dao<Penalite>
    {
        public PenaliteDao(MySqlConnection connection) :
            base(connection)
        {

        }
        public override int Add(Penalite penalite)
        {
            try
            {
                var sql = $"INSERT INTO penalite (id_retour, montant, raison)" +
                    $" VALUES ('{penalite.Id_retour}', '{penalite.Montant}','{penalite.Raison}');";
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
        public override int Update(Penalite penalite)
        {
            try
            {
                var sql = $"UPDATE penalite SET montant = '{penalite.Montant}', raison = '{penalite.Raison}', date_penalite = '{penalite.Date_penalite}', statut = '{penalite.Statut}' WHERE id_penalite = {penalite.Id_penalite};";

                Requete.CommandText = sql;
                var feed = Requete.ExecuteNonQuery();

                return feed > 0 ? 1 : 0;
            }
            catch (Exception)
            {
                return -1;
            }

        }
        public override int Delete(Penalite penalite)
        {
            try
            {
                var sql = $"DELETE FROM penalite WHERE id_retour = {penalite.Id_penalite};";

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
            var sql = "SELECT COUNT(*) FROM penalite;";
            Requete.CommandText = sql;
            count = Convert.ToInt32(Requete.ExecuteScalar());
            return count;
        }
        public override Penalite Get(object id)
        {
            try
            {
                Penalite penalite = new Penalite();

                var sql = $"SELECT * FROM penalite WHERE id_retour = {id};";
                Requete.CommandText = sql;

                while (Reader.Read())
                {

                    penalite.Id_penalite = int.Parse(Reader["id_penalite"].ToString());
                    penalite.Id_retour = int.Parse(Reader["id_retour"].ToString());
                    penalite.Montant = decimal.Parse(Reader["montant"].ToString());
                    penalite.Raison = Reader["raison"].ToString();
                    penalite.Date_penalite = DateTime.Parse(Reader["date_penalite"].ToString());
                    penalite.Statut = (Penalite.StatutPenalie)Enum.Parse(typeof(Penalite.StatutPenalie), Reader.GetString("statut"));

                    break;
                }
                Reader.Close();

                return penalite;

            }
            catch (Exception wa)
            {
                Console.WriteLine("Une erreur est survenue : " + wa.Message);
                return null;

            }

        }

        public override List<Penalite> GetAll()
        {
            try
            {
                List<Penalite> penalites = new List<Penalite>();

                var sql = "SELECT * FROM penalite;";
                Requete.CommandText = sql;
                Reader = Requete.ExecuteReader();

                while (Reader.Read())
                {
                    var penalite = new Penalite();
                    penalite.Id_penalite = int.Parse(Reader["id_penalite"].ToString());
                    penalite.Id_retour = int.Parse(Reader["id_retour"].ToString());
                    penalite.Montant = decimal.Parse(Reader["montant"].ToString());
                    penalite.Raison = Reader["raison"].ToString();
                    penalite.Date_penalite = DateTime.Parse(Reader["date_penalite"].ToString());
                    penalite.Statut = (Penalite.StatutPenalie)Enum.Parse(typeof(Penalite.StatutPenalie), Reader.GetString("statut"));
                    penalites.Add(penalite);

                }

                Reader.Close();

                return penalites;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Une erreur est survenue : " + ex.Message);
                return null;
            }

        }
    }
}
