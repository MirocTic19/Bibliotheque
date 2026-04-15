using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasseBibliotheque.DAO
{
    public class Connexion
    {
        private Connexion() { }

        private static MySqlConnection connection;
        public static MySqlConnection GetConnection()
        {
            if (connection == null)
            {
                try
                {
                    string chaineConnexion = "server=127.0.0.1;" +
                        "user=root;" +
                        "password=root;" +
                        "database=bibliotheque_db;" +
                        "port=3306";

                    connection = new MySqlConnection(chaineConnexion);
                    connection.Open();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Connexion echouee ! " + ex.Message);
                    connection = null;
                }

            }

            return connection;
        }
    }
}
