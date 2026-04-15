using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasseBibliotheque.Modele
{
    public class Penalite
    {
        private int id_penalite;
        private int id_retour;
        private Abonnes abonne;
        private decimal montant;
        private string raison;
        private DateTime date_penalite;
        public enum StatutPenalie { Pas, Payee, NonPayee, Annulee };

        public int Id_penalite { 
            get { return id_penalite; } 
            set { id_penalite = value; }
        }
        public int Id_retour
        {
            get { return id_retour; }
            set { id_retour = value; }
        }
        public Abonnes Abonne
        {
            get { return abonne; }
            set { abonne = value; }
        }
        public decimal Montant {
            get { return montant; }
            set { montant = value; }
        }
        public string Raison {
            get { return raison; }
            set { raison = value; }
        }
        public DateTime Date_penalite {
            get { return date_penalite; }
            set { date_penalite = value; }
        }
        public StatutPenalie Statut
        { get; set; }

    }
}
