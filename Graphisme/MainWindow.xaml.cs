using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ClasseBibliotheque.Modele;
using ClasseBibliotheque.DAO;
using MySql.Data.MySqlClient;

namespace WpfApp1
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MySqlConnection connection;
        private LivreDao livreDao;
        private AbonneDao abonneDao;
        private EmpruntDao empruntDao;

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            InitializeDAOs();
            LoadAllData();
        }

        private void InitializeDAOs()
        {
            try
            {
                connection = Connexion.GetConnection();
                if (connection != null && connection.State == System.Data.ConnectionState.Open)
                {
                    livreDao = new LivreDao(connection);
                    abonneDao = new AbonneDao(connection);
                    empruntDao = new EmpruntDao(connection);
                    MessageBox.Show("Connexion à la base de données établie avec succès !", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Erreur de connexion à la base de données.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'initialisation: " + ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAllData()
        {
            BtnActualiserLivres_Click(null, null);
            BtnActualiserAbonnes_Click(null, null);
            BtnActualiserEmprunts_Click(null, null);
        }

        #region Livres

        private void BtnAjouterLivre_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TitreLivre.Text) || string.IsNullOrWhiteSpace(AuteurLivre.Text))
                {
                    MessageBox.Show("Veuillez remplir tous les champs obligatoires.", "Attention", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var livre = new Livre
                {
                    Titre = TitreLivre.Text,
                    Auteur = AuteurLivre.Text,
                    Maison_edition = EditionLivre.Text,
                    Categorie = CategorieLivre.Text,
                    Date_d_edition = DateTime.Now,
                    Quantite = 1,
                    Disponible = true
                };

                int result = livreDao.Add(livre);
                if (result == 1)
                {
                    MessageBox.Show("Livre ajouté avec succès !", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                    ClearLivreFields();
                    BtnActualiserLivres_Click(null, null);
                }
                else
                {
                    MessageBox.Show("Erreur lors de l'ajout du livre.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnActualiserLivres_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var livres = livreDao.GetAll();
                if (livres != null)
                {
                    DataGridLivres.ItemsSource = livres;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des livres: " + ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearLivreFields()
        {
            TitreLivre.Clear();
            AuteurLivre.Clear();
            EditionLivre.Clear();
            CategorieLivre.Clear();
        }

        #endregion

        #region Abonnés

        private void BtnAjouterAbonne_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NomAbonne.Text) || string.IsNullOrWhiteSpace(PrenomAbonne.Text))
                {
                    MessageBox.Show("Veuillez remplir tous les champs obligatoires.", "Attention", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var abonne = new Abonnes
                {
                    Nom = NomAbonne.Text,
                    Prenom = PrenomAbonne.Text,
                    Email = EmailAbonne.Text,
                    Tel = TelAbonne.Text,
                    Date_Naissance = DateTime.Now.AddYears(-20),
                    Date_Inscription = DateTime.Now,
                    Adresse = "À compléter",
                    Etat = Abonnes.StatutAbonne.actif
                };

                int result = abonneDao.Add(abonne);
                if (result == 1)
                {
                    MessageBox.Show("Abonné ajouté avec succès !", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                    ClearAbonneFields();
                    BtnActualiserAbonnes_Click(null, null);
                }
                else
                {
                    MessageBox.Show("Erreur lors de l'ajout de l'abonné.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnActualiserAbonnes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var abonnes = abonneDao.GetAll();
                if (abonnes != null)
                {
                    DataGridAbonnes.ItemsSource = abonnes;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des abonnés: " + ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearAbonneFields()
        {
            NomAbonne.Clear();
            PrenomAbonne.Clear();
            EmailAbonne.Clear();
            TelAbonne.Clear();
        }

        #endregion

        #region Emprunts

        private void BtnAjouterEmprunt_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(IdAbonneEmprunt.Text, out int idAbonne) || 
                    !int.TryParse(IdLivreEmprunt.Text, out int idLivre))
                {
                    MessageBox.Show("Les IDs doivent être des nombres entiers.", "Attention", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Récupérer les objets
                var abonne = abonneDao.Get(idAbonne);
                var livre = livreDao.Get(idLivre);

                if (abonne == null || livre == null)
                {
                    MessageBox.Show("Abonné ou livre introuvable.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var emprunt = new Emprunt
                {
                    Abonnes = abonne,
                    Livre = livre,
                    Date_emprunt = DateTime.Now,
                    Date_retour = DateTime.Now.AddDays(14)
                };

                int result = empruntDao.Add(emprunt);
                if (result == 1)
                {
                    MessageBox.Show("Emprunt enregistré avec succès !", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                    ClearEmpruntFields();
                    BtnActualiserEmprunts_Click(null, null);
                }
                else
                {
                    MessageBox.Show("Erreur lors de l'enregistrement de l'emprunt.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnActualiserEmprunts_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var emprunts = empruntDao.GetAll();
                if (emprunts != null)
                {
                    DataGridEmprunts.ItemsSource = emprunts;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des emprunts: " + ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearEmpruntFields()
        {
            IdAbonneEmprunt.Clear();
            IdLivreEmprunt.Clear();
        }

        #endregion
    }
}
