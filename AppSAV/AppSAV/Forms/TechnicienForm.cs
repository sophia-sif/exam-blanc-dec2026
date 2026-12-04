using System.Drawing;
using System.Reflection.Emit;
using static System.Net.Mime.MediaTypeNames;

namespace AppSAV;

public class TechnicienForm : Form
{
    private readonly int idTechnicien;

    private DataGridView tableau;

    public TechnicienForm(int idTechnicien)
    {
        this.idTechnicien = idTechnicien;

        Text =
            "AppSAV - Espace technicien";

        Width = 1100;
        Height = 650;

        StartPosition =
            FormStartPosition.CenterScreen;

        Label titre =
            new Label();

        titre.Text =
            "ESPACE TECHNICIEN";

        titre.Font =
            new Font(
                "Arial",
                22,
                FontStyle.Bold
            );

        titre.Left = 30;
        titre.Top = 25;

        titre.AutoSize = true;

        Button btnTraiter =
            new Button();

        btnTraiter.Text =
            "Traiter une demande";

        btnTraiter.Left = 30;
        btnTraiter.Top = 80;

        btnTraiter.Width = 180;
        btnTraiter.Height = 40;

        btnTraiter.Click +=
            TraiterDemande;

        Button btnActualiser =
            new Button();

        btnActualiser.Text =
            "Actualiser";

        btnActualiser.Left = 230;
        btnActualiser.Top = 80;

        btnActualiser.Width = 150;
        btnActualiser.Height = 40;

        btnActualiser.Click +=
            (s, e) =>
                ChargerDemandes();

        Button btnStats =
            new Button();

        btnStats.Text =
            "Statistiques";

        btnStats.Left = 400;
        btnStats.Top = 80;

        btnStats.Width = 150;
        btnStats.Height = 40;

        btnStats.Click +=
            AfficherStatistiques;

        Button btnDeconnexion =
            new Button();

        btnDeconnexion.Text =
            "Déconnexion";

        btnDeconnexion.Left = 570;
        btnDeconnexion.Top = 80;

        btnDeconnexion.Width = 150;
        btnDeconnexion.Height = 40;

        btnDeconnexion.Click +=
            (s, e) => Close();

        tableau =
            new DataGridView();

        tableau.Left = 30;
        tableau.Top = 140;

        tableau.Width = 1020;
        tableau.Height = 420;

        tableau.ReadOnly = true;

        tableau.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        tableau.AllowUserToAddRows =
            false;

        tableau.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        Controls.Add(titre);
        Controls.Add(btnTraiter);
        Controls.Add(btnActualiser);
        Controls.Add(btnStats);
        Controls.Add(btnDeconnexion);
        Controls.Add(tableau);

        ChargerDemandes();
    }

    private void ChargerDemandes()
    {
        tableau.DataSource =
            Database.GetToutesDemandes();
    }

    private void TraiterDemande(
        object? sender,
        EventArgs e)
    {
        if (tableau.CurrentRow == null)
        {
            MessageBox.Show(
                "Sélectionne une demande."
            );

            return;
        }

        int idDemande =
            Convert.ToInt32(
                tableau.CurrentRow
                    .Cells["ID"]
                    .Value
            );

        Form fenetre =
            new Form();

        fenetre.Text =
            "Traiter la demande";

        fenetre.Width = 650;
        fenetre.Height = 500;

        fenetre.StartPosition =
            FormStartPosition.CenterParent;

        Label labelStatut =
            new Label();

        labelStatut.Text =
            "Statut";

        labelStatut.Left = 30;
        labelStatut.Top = 25;

        ComboBox statut =
            new ComboBox();

        statut.Left = 30;
        statut.Top = 50;

        statut.Width = 500;

        statut.DropDownStyle =
            ComboBoxStyle.DropDownList;

        statut.Items.Add("En attente");
        statut.Items.Add("En cours");
        statut.Items.Add("Résolue");
        statut.Items.Add("Fermée");

        statut.SelectedItem =
            tableau.CurrentRow
                .Cells["Statut"]
                .Value?
                .ToString();

        Label labelTechnicien =
            new Label();

        labelTechnicien.Text =
            "Technicien";

        labelTechnicien.Left = 30;
        labelTechnicien.Top = 95;

        ComboBox technicien =
            new ComboBox();

        technicien.Left = 30;
        technicien.Top = 120;

        technicien.Width = 500;

        technicien.DropDownStyle =
            ComboBoxStyle.DropDownList;

        foreach (
            var tech
            in Database.GetTechniciens())
        {
            technicien.Items.Add(
                new TechnicienItem(
                    tech.id,
                    tech.nom
                )
            );
        }

        for (
            int i = 0;
            i < technicien.Items.Count;
            i++)
        {
            if (
                technicien.Items[i]
                    is TechnicienItem item
                &&
                item.Id == idTechnicien
            )
            {
                technicien.SelectedIndex = i;
            }
        }

        Label labelReponse =
            new Label();

        labelReponse.Text =
            "Réponse";

        labelReponse.Left = 30;
        labelReponse.Top = 165;

        TextBox reponse =
            new TextBox();

        reponse.Left = 30;
        reponse.Top = 190;

        reponse.Width = 500;
        reponse.Height = 80;

        reponse.Multiline = true;

        Label labelCommentaire =
            new Label();

        labelCommentaire.Text =
            "Ajouter un commentaire";

        labelCommentaire.Left = 30;
        labelCommentaire.Top = 285;

        TextBox commentaire =
            new TextBox();

        commentaire.Left = 30;
        commentaire.Top = 310;

        commentaire.Width = 500;
        commentaire.Height = 60;

        commentaire.Multiline = true;

        Button btnEnregistrer =
            new Button();

        btnEnregistrer.Text =
            "Enregistrer";

        btnEnregistrer.Left = 200;
        btnEnregistrer.Top = 390;

        btnEnregistrer.Width = 150;
        btnEnregistrer.Height = 40;

        btnEnregistrer.Click +=
            (s, e) =>
            {
                int? idTech = null;

                if (
                    technicien.SelectedItem
                        is TechnicienItem item)
                {
                    idTech = item.Id;
                }

                Database.ModifierDemande(
                    idDemande,
                    statut.Text,
                    reponse.Text,
                    idTech
                );

                if (
                    !string.IsNullOrWhiteSpace(
                        commentaire.Text)
                )
                {
                    Database.AjouterCommentaire(
                        idDemande,
                        commentaire.Text
                    );
                }

                MessageBox.Show(
                    "Demande mise à jour."
                );

                fenetre.Close();

                ChargerDemandes();
            };

        fenetre.Controls.Add(labelStatut);
        fenetre.Controls.Add(statut);

        fenetre.Controls.Add(
            labelTechnicien
        );

        fenetre.Controls.Add(
            technicien
        );

        fenetre.Controls.Add(
            labelReponse
        );

        fenetre.Controls.Add(
            reponse
        );

        fenetre.Controls.Add(
            labelCommentaire
        );

        fenetre.Controls.Add(
            commentaire
        );

        fenetre.Controls.Add(
            btnEnregistrer
        );

        fenetre.ShowDialog(this);
    }

    private void AfficherStatistiques(
        object? sender,
        EventArgs e)
    {
        Form fenetre =
            new Form();

        fenetre.Text =
            "Statistiques";

        fenetre.Width = 500;
        fenetre.Height = 400;

        DataGridView tableauStats =
            new DataGridView();

        tableauStats.Left = 30;
        tableauStats.Top = 30;

        tableauStats.Width = 420;
        tableauStats.Height = 280;

        tableauStats.ReadOnly = true;

        tableauStats.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        tableauStats.DataSource =
            Database.GetStatistiques();

        fenetre.Controls.Add(
            tableauStats
        );

        fenetre.ShowDialog(this);
    }

    private class TechnicienItem
    {
        public int Id { get; }

        public string Nom { get; }

        public TechnicienItem(
            int id,
            string nom)
        {
            Id = id;
            Nom = nom;
        }

        public override string ToString()
        {
            return Nom;
        }
    }
}