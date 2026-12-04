using Microsoft.Data.Sqlite;
using System.Data;

namespace AppSAV;

public static class Database
{
    private const string ConnectionString = "Data Source=sav.db";

    // Connexion à SQLite
    public static SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(ConnectionString);

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = "PRAGMA foreign_keys = ON;";

        command.ExecuteNonQuery();

        return connection;
    }

    // Création des tables
    public static void Initialize()
    {
        using var connection = GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = @"
CREATE TABLE IF NOT EXISTS client
(
    id_client INTEGER PRIMARY KEY AUTOINCREMENT,
    prenom TEXT NOT NULL,
    nom TEXT NOT NULL,
    email TEXT NOT NULL UNIQUE,
    telephone TEXT
);

CREATE TABLE IF NOT EXISTS technicien
(
    id_technicien INTEGER PRIMARY KEY AUTOINCREMENT,
    nom TEXT NOT NULL,
    email TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS produit
(
    id_produit INTEGER PRIMARY KEY AUTOINCREMENT,
    nom TEXT NOT NULL,
    ref TEXT NOT NULL UNIQUE,
    date_achat TEXT,
    garantie INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS demande_sav
(
    id_demande INTEGER PRIMARY KEY AUTOINCREMENT,
    date TEXT NOT NULL,
    description TEXT NOT NULL,
    statut TEXT NOT NULL DEFAULT 'En attente',
    reponse TEXT,

    id_client INTEGER NOT NULL,
    id_produit INTEGER NOT NULL,
    id_technicien INTEGER,

    FOREIGN KEY (id_client)
        REFERENCES client(id_client),

    FOREIGN KEY (id_produit)
        REFERENCES produit(id_produit),

    FOREIGN KEY (id_technicien)
        REFERENCES technicien(id_technicien)
);

CREATE TABLE IF NOT EXISTS commentaire
(
    id_commentaire INTEGER PRIMARY KEY AUTOINCREMENT,
    contenu TEXT NOT NULL,
    date TEXT NOT NULL,

    id_demande INTEGER NOT NULL,

    FOREIGN KEY (id_demande)
        REFERENCES demande_sav(id_demande)
        ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS utilisateur
(
    id_utilisateur INTEGER PRIMARY KEY AUTOINCREMENT,
    email TEXT NOT NULL UNIQUE,
    mot_de_passe TEXT NOT NULL,
    role TEXT NOT NULL,

    id_client INTEGER,
    id_technicien INTEGER,

    FOREIGN KEY (id_client)
        REFERENCES client(id_client),

    FOREIGN KEY (id_technicien)
        REFERENCES technicien(id_technicien)
);
";

        command.ExecuteNonQuery();

        AjouterDonneesTest();
    }

    // Ajout de données pour tester l'application
    private static void AjouterDonneesTest()
    {
        using var connection = GetConnection();

        Executer(connection, @"
INSERT OR IGNORE INTO client
(prenom, nom, email, telephone)
VALUES
('Sarah', 'Martin', 'client@test.fr', '0600000000');
");

        Executer(connection, @"
INSERT OR IGNORE INTO technicien
(nom, email)
VALUES
('Yanis Dupont', 'tech@test.fr');
");

        Executer(connection, @"
INSERT OR IGNORE INTO produit
(nom, ref, date_achat, garantie)
VALUES
('Ordinateur HP', 'HP-001', '2026-09-01', 1);
");

        Executer(connection, @"
INSERT OR IGNORE INTO utilisateur
(email, mot_de_passe, role, id_client)

SELECT
'client@test.fr',
'1234',
'Client',
id_client

FROM client

WHERE email = 'client@test.fr';
");

        Executer(connection, @"
INSERT OR IGNORE INTO utilisateur
(email, mot_de_passe, role, id_technicien)

SELECT
'tech@test.fr',
'1234',
'Technicien',
id_technicien

FROM technicien

WHERE email = 'tech@test.fr';
");

        Executer(connection, @"
INSERT OR IGNORE INTO utilisateur
(email, mot_de_passe, role)

VALUES
('admin@test.fr', '1234', 'Administrateur');
");
    }

    private static void Executer(
        SqliteConnection connection,
        string sql)
    {
        using var command = connection.CreateCommand();

        command.CommandText = sql;

        command.ExecuteNonQuery();
    }

    // Connexion d'un utilisateur
    public static (string role, int id) Connexion(
        string email,
        string motDePasse)
    {
        using var connection = GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = @"
SELECT
    role,
    COALESCE(id_client, id_technicien, 0)

FROM utilisateur

WHERE email = $email
AND mot_de_passe = $password;
";

        command.Parameters.AddWithValue(
            "$email",
            email
        );

        command.Parameters.AddWithValue(
            "$password",
            motDePasse
        );

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            return
            (
                reader.GetString(0),
                reader.GetInt32(1)
            );
        }

        return ("", 0);
    }

    // Récupérer les demandes d'un client
    public static DataTable GetDemandesClient(
        int idClient)
    {
        using var connection = GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = @"
SELECT

d.id_demande AS ID,
d.date AS Date,
p.nom AS Produit,
d.description AS Description,
d.statut AS Statut,

COALESCE(
    t.nom,
    'Non attribué'
) AS Technicien,

COALESCE(
    d.reponse,
    ''
) AS Réponse

FROM demande_sav d

JOIN produit p
ON p.id_produit = d.id_produit

LEFT JOIN technicien t
ON t.id_technicien = d.id_technicien

WHERE d.id_client = $client

ORDER BY d.id_demande DESC;
";

        command.Parameters.AddWithValue(
            "$client",
            idClient
        );

        return ChargerTable(command);
    }

    // Récupérer toutes les demandes
    public static DataTable GetToutesDemandes()
    {
        using var connection = GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = @"
SELECT

d.id_demande AS ID,

c.prenom || ' ' || c.nom AS Client,

p.nom AS Produit,

d.date AS Date,

d.statut AS Statut,

COALESCE(
    t.nom,
    'Non attribué'
) AS Technicien,

d.description AS Description,

COALESCE(
    d.reponse,
    ''
) AS Réponse

FROM demande_sav d

JOIN client c
ON c.id_client = d.id_client

JOIN produit p
ON p.id_produit = d.id_produit

LEFT JOIN technicien t
ON t.id_technicien = d.id_technicien

ORDER BY d.id_demande DESC;
";

        return ChargerTable(command);
    }

    // Liste des produits
    public static List<(int id, string nom)> GetProduits()
    {
        using var connection = GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText =
            "SELECT id_produit, nom FROM produit ORDER BY nom;";

        using var reader = command.ExecuteReader();

        var liste =
            new List<(int, string)>();

        while (reader.Read())
        {
            liste.Add
            (
                (
                    reader.GetInt32(0),
                    reader.GetString(1)
                )
            );
        }

        return liste;
    }

    // Liste des techniciens
    public static List<(int id, string nom)> GetTechniciens()
    {
        using var connection = GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText =
            "SELECT id_technicien, nom FROM technicien ORDER BY nom;";

        using var reader = command.ExecuteReader();

        var liste =
            new List<(int, string)>();

        while (reader.Read())
        {
            liste.Add
            (
                (
                    reader.GetInt32(0),
                    reader.GetString(1)
                )
            );
        }

        return liste;
    }

    // Ajouter une demande SAV
    public static void AjouterDemande(
        int idClient,
        int idProduit,
        string description)
    {
        using var connection = GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = @"
INSERT INTO demande_sav
(
    date,
    description,
    statut,
    id_client,
    id_produit
)

VALUES
(
    $date,
    $description,
    'En attente',
    $client,
    $produit
);
";

        command.Parameters.AddWithValue(
            "$date",
            DateTime.Now.ToString(
                "yyyy-MM-dd HH:mm"
            )
        );

        command.Parameters.AddWithValue(
            "$description",
            description
        );

        command.Parameters.AddWithValue(
            "$client",
            idClient
        );

        command.Parameters.AddWithValue(
            "$produit",
            idProduit
        );

        command.ExecuteNonQuery();
    }

    // Modifier une demande
    public static void ModifierDemande(
        int idDemande,
        string statut,
        string reponse,
        int? idTechnicien)
    {
        using var connection = GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = @"
UPDATE demande_sav

SET

statut = $statut,
reponse = $reponse,
id_technicien = $technicien

WHERE id_demande = $id;
";

        command.Parameters.AddWithValue(
            "$statut",
            statut
        );

        command.Parameters.AddWithValue(
            "$reponse",
            reponse
        );

        command.Parameters.AddWithValue(
            "$id",
            idDemande
        );

        command.Parameters.AddWithValue(
            "$technicien",
            idTechnicien.HasValue
                ? idTechnicien.Value
                : DBNull.Value
        );

        command.ExecuteNonQuery();
    }

    // Ajouter un commentaire
    public static void AjouterCommentaire(
        int idDemande,
        string contenu)
    {
        using var connection = GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = @"
INSERT INTO commentaire
(
    contenu,
    date,
    id_demande
)

VALUES
(
    $contenu,
    $date,
    $demande
);
";

        command.Parameters.AddWithValue(
            "$contenu",
            contenu
        );

        command.Parameters.AddWithValue(
            "$date",
            DateTime.Now.ToString(
                "yyyy-MM-dd HH:mm"
            )
        );

        command.Parameters.AddWithValue(
            "$demande",
            idDemande
        );

        command.ExecuteNonQuery();
    }

    // Statistiques
    public static DataTable GetStatistiques()
    {
        using var connection = GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = @"
SELECT

statut AS Statut,
COUNT(*) AS Nombre

FROM demande_sav

GROUP BY statut;
";

        return ChargerTable(command);
    }

    // Produits pour l'administrateur
    public static DataTable GetProduitsTable()
    {
        using var connection = GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = @"
SELECT

id_produit AS ID,
nom AS Produit,
ref AS Référence,
date_achat AS Achat,

CASE

WHEN garantie = 1
THEN 'Oui'

ELSE 'Non'

END AS Garantie

FROM produit;
";

        return ChargerTable(command);
    }

    // Ajouter un produit
    public static void AjouterProduit(
        string nom,
        string reference,
        string dateAchat,
        bool garantie)
    {
        using var connection = GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = @"
INSERT INTO produit
(
    nom,
    ref,
    date_achat,
    garantie
)

VALUES
(
    $nom,
    $ref,
    $date,
    $garantie
);
";

        command.Parameters.AddWithValue(
            "$nom",
            nom
        );

        command.Parameters.AddWithValue(
            "$ref",
            reference
        );

        command.Parameters.AddWithValue(
            "$date",
            dateAchat
        );

        command.Parameters.AddWithValue(
            "$garantie",
            garantie ? 1 : 0
        );

        command.ExecuteNonQuery();
    }

    private static DataTable ChargerTable(
        SqliteCommand command)
    {
        using var reader =
            command.ExecuteReader();

        var table =
            new DataTable();

        table.Load(reader);

        return table;
    }
}