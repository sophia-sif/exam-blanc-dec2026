<?php
if (session_status() === PHP_SESSION_NONE) {
    session_start();
}

if (!isset($_SESSION['panier'])) {
    $_SESSION['panier'] = [];
}

$nbArticles = array_sum($_SESSION['panier']);
$isConnected = isset($_SESSION['user_id']);
$username = $_SESSION['username'] ?? '';
?>
<!DOCTYPE html>
<html lang="fr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Vinyle Shop - Vente de Vinyles</title>
    <link rel="stylesheet" href="../css/style.css">
</head>
<body>
    <header>
        <nav>
            <div class="logo">
                <h1>💿 Vinyle Shop</h1>
            </div>

            <ul class="menu">
                <li><a href="index.php">🏠 Accueil</a></li>
                <li><a href="statistiques.php">📊 Statistiques</a></li>
                <li><a href="panier.php">🛒 Panier (<?php echo $nbArticles; ?>)</a></li>

                <?php if ($isConnected): ?>
                    <li><a href="historique.php">📦 Mes commandes</a></li>
                    <li><a href="profil.php">👤 <?php echo htmlspecialchars($username); ?></a></li>
                    <li><a href="deconnexion.php">🚪 Déconnexion</a></li>
                <?php else: ?>
                    <li><a href="connexion.php">🔐 Connexion</a></li>
                    <li><a href="inscription.php">📝 Inscription</a></li>
                <?php endif; ?>
            </ul>
        </nav>
    </header>

    <main>