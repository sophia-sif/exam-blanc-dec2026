using AppSAV.Forms;
using System;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace AppSAV;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Création de la base de données
        Database.Initialize();

        // Ouverture de la fenêtre de connexion
        Application.Run(new LoginForm());
    }
}