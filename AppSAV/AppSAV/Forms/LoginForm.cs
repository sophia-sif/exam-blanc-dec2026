using AppSAV.Forms;
using System.Drawing;
using System.Reflection.Emit;
using static System.Net.Mime.MediaTypeNames;

namespace AppSAV;

public class LoginForm : Form
{
    private TextBox txtEmail;
    private TextBox txtPassword;
    private Label lblMessage;

    public LoginForm()
    {
        Text = "AppSAV - Connexion";

        Width = 500;
        Height = 400;

        StartPosition =
            FormStartPosition.CenterScreen;

        BackColor = Color.White;

        Label titre = new Label();

        titre.Text = "APPSAV";

        titre.Font =
            new Font(
                "Arial",
                24,
                FontStyle.Bold
            );

        titre.AutoSize = true;

        titre.Left = 185;
        titre.Top = 40;

        Label labelEmail = new Label();

        labelEmail.Text = "Email";

        labelEmail.Left = 70;
        labelEmail.Top = 120;

        labelEmail.AutoSize = true;

        txtEmail = new TextBox();

        txtEmail.Left = 70;
        txtEmail.Top = 145;

        txtEmail.Width = 340;

        Label labelPassword = new Label();

        labelPassword.Text =
            "Mot de passe";

        labelPassword.Left = 70;
        labelPassword.Top = 190;

        labelPassword.AutoSize = true;

        txtPassword = new TextBox();

        txtPassword.Left = 70;
        txtPassword.Top = 215;

        txtPassword.Width = 340;

        txtPassword.PasswordChar = '*';

        Button btnConnexion =
            new Button();

        btnConnexion.Text =
            "Se connecter";

        btnConnexion.Left = 160;
        btnConnexion.Top = 265;

        btnConnexion.Width = 180;
        btnConnexion.Height = 40;

        btnConnexion.Click += Connexion;

        lblMessage =
            new Label();

        lblMessage.Left = 70;
        lblMessage.Top = 320;

        lblMessage.AutoSize = true;

        lblMessage.ForeColor =
            Color.Red;

        Controls.Add(titre);
        Controls.Add(labelEmail);
        Controls.Add(txtEmail);
        Controls.Add(labelPassword);
        Controls.Add(txtPassword);
        Controls.Add(btnConnexion);
        Controls.Add(lblMessage);
    }

    private void Connexion(
        object? sender,
        EventArgs e)
    {
        var resultat =
            Database.Connexion(
                txtEmail.Text.Trim(),
                txtPassword.Text
            );

        if (resultat.role == "")
        {
            lblMessage.Text =
                "Email ou mot de passe incorrect.";

            return;
        }

        Hide();

        Form formulaire;

        if (resultat.role == "Client")
        {
            formulaire =
                new ClientForm(
                    resultat.id
                );
        }
        else if (
            resultat.role ==
            "Technicien")
        {
            formulaire =
                new TechnicienForm(
                    resultat.id
                );
        }
        else
        {
            formulaire =
                new AdminForm();
        }

        formulaire.FormClosed +=
            (s, args) => Show();

        formulaire.Show();
    }
}