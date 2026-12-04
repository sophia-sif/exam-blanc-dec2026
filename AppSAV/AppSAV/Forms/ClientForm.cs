using System.Drawing;
using System.Reflection.Emit;
using static System.Net.Mime.MediaTypeNames;

namespace AppSAV;

public class ClientForm : Form
{
    private readonly int idClient;

    private DataGridView tableau;

    public ClientForm(int idClient)
    {
        this.idClient = idClient;

        Text = "AppSAV - Espace client";

        Width = 1000;
        Height = 650;

        StartPosition =
            FormStartPosition.CenterScreen;

        Label titre =
            new Label();

        titre.Text =
            "ESPACE CLIENT";

        titre.Font =
            new Font(
                "Arial",
                22,
                FontStyle.Bold
            );

        titre.Left = 30;
        titre.Top = 25;

        titre.AutoSize = true;

        Button btnNouvelle =
            new Button();

        btnNouvelle.Text =
            "Créer une demande";

        btnNouvelle.Left = 30;
        btnNouvelle.Top = 80;

        btnNouvelle.Width = 180;
        btnNouvelle.Height = 40;

        btnNouvelle.Click +=
            NouvelleDemande;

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

        Button btnDeconnexion =
            new Button();

        btnDeconnexion.Text =
            "Déconnexion";

        btnDeconnexion.Left = 400;
        btnDeconnexion.Top = 80;

        btnDeconnexion.Width = 150;
        btnDeconnexion.Height = 40;

        btnDeconnexion.Click +=
            (s, e) => Close();

        tableau =
            new DataGridView();

        tableau.Left = 30;
        tableau.Top = 140;

        tableau.Width = 920;
        tableau.Height = 420;

        tableau.ReadOnly = true;

        tableau.AllowUserToAddRows =
            false;

        tableau.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        Controls.Add(titre);
        Controls.Add(btnNouvelle);
        Controls.Add(btnActualiser);
        Controls.Add(btnDeconnexion);
        Controls.Add(tableau);

        ChargerDemandes();
    }

    private void ChargerDemandes()
    {
        tableau.DataSource =
            Database.GetDemandesClient(
                idClient
            );
    }

    private void NouvelleDemande(
        object? sender,
        EventArgs e)
    {
        Form fenetre =
            new Form();

        fenetre.Text =
            "Nouvelle demande SAV";

        fenetre.Width = 600;
        fenetre.Height = 450;

        fenetre.StartPosition =
            FormStartPosition.CenterParent;

        Label labelProduit =
            new Label();

        labelProduit.Text =
            "Produit";

        labelProduit.Left = 30;
        labelProduit.Top = 30;

        ComboBox listeProduit =
            new ComboBox();

        listeProduit.Left = 30;
        listeProduit.Top = 55;

        listeProduit.Width = 500;

        listeProduit.DropDownStyle =
            ComboBoxStyle.DropDownList;

        foreach (
            var produit
            in Database.GetProduits())
        {
            listeProduit.Items.Add(
                new ProduitItem(
                    produit.id,
                    produit.nom
                )
            );
        }

        if (listeProduit.Items.Count > 0)
        {
            listeProduit.SelectedIndex = 0;
        }

        Label labelDescription =
            new Label();

        labelDescription.Text =
            "Description du problème";

        labelDescription.Left = 30;
        labelDescription.Top = 105;

        TextBox description =
            new TextBox();

        description.Left = 30;
        description.Top = 130;

        description.Width = 500;
        description.Height = 100;

        description.Multiline = true;

        Button btnEnvoyer =
            new Button();

        btnEnvoyer.Text =
            "Envoyer";

        btnEnvoyer.Left = 200;
        btnEnvoyer.Top = 270;

        btnEnvoyer.Width = 150;
        btnEnvoyer.Height = 40;

        btnEnvoyer.Click +=
            (s, e) =>
            {
                if (
                    listeProduit.SelectedItem
                        is not ProduitItem produit
                    ||
                    string.IsNullOrWhiteSpace(
                        description.Text)
                )
                {
                    MessageBox.Show(
                        "Choisis un produit et écris une description."
                    );

                    return;
                }

                Database.AjouterDemande(
                    idClient,
                    produit.Id,
                    description.Text.Trim()
                );

                MessageBox.Show(
                    "Demande créée avec succès."
                );

                fenetre.Close();

                ChargerDemandes();
            };

        fenetre.Controls.Add(
            labelProduit
        );

        fenetre.Controls.Add(
            listeProduit
        );

        fenetre.Controls.Add(
            labelDescription
        );

        fenetre.Controls.Add(
            description
        );

        fenetre.Controls.Add(
            btnEnvoyer
        );

        fenetre.ShowDialog(this);
    }

    private class ProduitItem
    {
        public int Id { get; }

        public string Nom { get; }

        public ProduitItem(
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