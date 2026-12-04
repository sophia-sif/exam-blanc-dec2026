using System.Drawing;
using System.Reflection.Emit;
using static System.Net.Mime.MediaTypeNames;

namespace AppSAV;

public class AdminForm : Form
{
    public AdminForm()
    {
        Text =
            "AppSAV - Administration";

        Width = 800;
        Height = 500;

        StartPosition =
            FormStartPosition.CenterScreen;

        Label titre =
            new Label();

        titre.Text =
            "ADMINISTRATION";

        titre.Font =
            new Font(
                "Arial",
                22,
                FontStyle.Bold
            );

        titre.Left = 30;
        titre.Top = 30;

        titre.AutoSize = true;

        Button btnProduits =
            new Button();

        btnProduits.Text =
            "Gérer les produits";

        btnProduits.Left = 30;
        btnProduits.Top = 100;

        btnProduits.Width = 200;
        btnProduits.Height = 45;

        btnProduits.Click +=
            GererProduits;

        Button btnStats =
            new Button();

        btnStats.Text =
            "Statistiques";

        btnStats.Left = 250;
        btnStats.Top = 100;

        btnStats.Width = 180;
        btnStats.Height = 45;

        btnStats.Click +=
            AfficherStatistiques;

        Button btnDeconnexion =
            new Button();

        btnDeconnexion.Text =
            "Déconnexion";

        btnDeconnexion.Left = 450;
        btnDeconnexion.Top = 100;

        btnDeconnexion.Width = 150;
        btnDeconnexion.Height = 45;

        btnDeconnexion.Click +=
            (s, e) => Close();

        Controls.Add(titre);
        Controls.Add(btnProduits);
        Controls.Add(btnStats);
        Controls.Add(btnDeconnexion);
    }

    private void GererProduits(
        object? sender,
        EventArgs e)
    {
        Form fenetre =
            new Form();

        fenetre.Text =
            "Gestion des produits";

        fenetre.Width = 850;
        fenetre.Height = 550;

        fenetre.StartPosition =
            FormStartPosition.CenterParent;

        DataGridView tableau =
            new DataGridView();

        tableau.Left = 30;
        tableau.Top = 30;

        tableau.Width = 760;
        tableau.Height = 300;

        tableau.ReadOnly = true;

        tableau.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        tableau.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        tableau.DataSource =
            Database.GetProduitsTable();

        Button btnAjouter =
            new Button();

        btnAjouter.Text =
            "Ajouter un produit";

        btnAjouter.Left = 250;
        btnAjouter.Top = 360;

        btnAjouter.Width = 180;
        btnAjouter.Height = 45;

        btnAjouter.Click +=
            (s, e) =>
            {
                AjouterProduit();

                tableau.DataSource =
                    Database.GetProduitsTable();
            };

        fenetre.Controls.Add(tableau);
        fenetre.Controls.Add(btnAjouter);

        fenetre.ShowDialog(this);
    }

    private void AjouterProduit()
    {
        Form fenetre =
            new Form();

        fenetre.Text =
            "Ajouter un produit";

        fenetre.Width = 550;
        fenetre.Height = 450;

        fenetre.StartPosition =
            FormStartPosition.CenterParent;

        Label labelNom =
            new Label();

        labelNom.Text =
            "Nom du produit";

        labelNom.Left = 30;
        labelNom.Top = 30;

        TextBox nom =
            new TextBox();

        nom.Left = 30;
        nom.Top = 55;

        nom.Width = 450;

        Label labelRef =
            new Label();

        labelRef.Text =
            "Référence";

        labelRef.Left = 30;
        labelRef.Top = 100;

        TextBox reference =
            new TextBox();

        reference.Left = 30;
        reference.Top = 125;

        reference.Width = 450;

        Label labelDate =
            new Label();

        labelDate.Text =
            "Date d'achat";

        labelDate.Left = 30;
        labelDate.Top = 170;

        TextBox date =
            new TextBox();

        date.Left = 30;
        date.Top = 195;

        date.Width = 450;

        date.Text =
            DateTime.Now.ToString(
                "yyyy-MM-dd"
            );

        CheckBox garantie =
            new CheckBox();

        garantie.Text =
            "Produit sous garantie";

        garantie.Left = 30;
        garantie.Top = 240;

        Button btnAjouter =
            new Button();

        btnAjouter.Text =
            "Ajouter";

        btnAjouter.Left = 190;
        btnAjouter.Top = 290;

        btnAjouter.Width = 150;
        btnAjouter.Height = 40;

        btnAjouter.Click +=
            (s, e) =>
            {
                if (
                    string.IsNullOrWhiteSpace(
                        nom.Text)
                    ||
                    string.IsNullOrWhiteSpace(
                        reference.Text)
                )
                {
                    MessageBox.Show(
                        "Remplis tous les champs."
                    );

                    return;
                }

                try
                {
                    Database.AjouterProduit(
                        nom.Text.Trim(),
                        reference.Text.Trim(),
                        date.Text.Trim(),
                        garantie.Checked
                    );

                    MessageBox.Show(
                        "Produit ajouté."
                    );

                    fenetre.Close();
                }
                catch
                {
                    MessageBox.Show(
                        "Cette référence existe déjà."
                    );
                }
            };

        fenetre.Controls.Add(labelNom);
        fenetre.Controls.Add(nom);

        fenetre.Controls.Add(labelRef);
        fenetre.Controls.Add(reference);

        fenetre.Controls.Add(labelDate);
        fenetre.Controls.Add(date);

        fenetre.Controls.Add(garantie);
        fenetre.Controls.Add(btnAjouter);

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

        DataGridView tableau =
            new DataGridView();

        tableau.Left = 30;
        tableau.Top = 30;

        tableau.Width = 420;
        tableau.Height = 280;

        tableau.ReadOnly = true;

        tableau.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        tableau.DataSource =
            Database.GetStatistiques();

        fenetre.Controls.Add(
            tableau
        );

        fenetre.ShowDialog(this);
    }
}