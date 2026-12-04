<?php
require_once '../config/database.php';
require_once '../includes/header.php';

// Rediriger vers la connexion si pas connecté
if (!isset($_SESSION['user_id'])) {
    $_SESSION['redirect_after_login'] = 'commander.php';
    header('Location: connexion.php');
    exit;
}

// Rediriger si le panier est vide
if (empty($_SESSION['panier'])) {
    header('Location: panier.php');
    exit;
}

$conn = getConnection();
$message = '';

// Récupérer les infos de l'utilisateur
$query = "SELECT username, email FROM users WHERE id = ?";
$stmt = $conn->prepare($query);
$stmt->execute([$_SESSION['user_id']]);
$user = $stmt->fetch(PDO::FETCH_ASSOC);

// Traitement du formulaire
if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $nom = $_POST['nom'] ?? $user['username'];
    $email = $_POST['email'] ?? $user['email'];
    $adresse = $_POST['adresse'] ?? '';
    
    // Validation basique
    if (!empty($nom) && !empty($email) && !empty($adresse)) {
        try {
            // Calculer le total
            $ids = array_keys($_SESSION['panier']);
            $placeholders = implode(',', array_fill(0, count($ids), '?'));
            $query = "SELECT * FROM products WHERE id IN ($placeholders)";
            $stmt = $conn->prepare($query);
            $stmt->execute($ids);
            $produits = $stmt->fetchAll(PDO::FETCH_ASSOC);
            
            $total = 0;
            foreach ($produits as $produit) {
                $total += $produit['price'] * $_SESSION['panier'][$produit['id']];
            }
            
            // Commencer une transaction
            $conn->beginTransaction();
            
            // Insérer la commande AVEC user_id
            $query = "INSERT INTO orders (user_id, customer_name, email, address, total) VALUES (?, ?, ?, ?, ?)";
            $stmt = $conn->prepare($query);
            $stmt->execute([$_SESSION['user_id'], $nom, $email, $adresse, $total]);
            $orderId = $conn->lastInsertId();
            
            // Insérer les articles
            $query = "INSERT INTO order_items (order_id, product_id, quantity, price) VALUES (?, ?, ?, ?)";
            $stmt = $conn->prepare($query);
            
            foreach ($produits as $produit) {
                $quantite = $_SESSION['panier'][$produit['id']];
                $stmt->execute([$orderId, $produit['id'], $quantite, $produit['price']]);
                
                // Mettre à jour le stock
                $updateQuery = "UPDATE products SET stock = stock - ? WHERE id = ?";
                $updateStmt = $conn->prepare($updateQuery);
                $updateStmt->execute([$quantite, $produit['id']]);
            }
            
            // Valider la transaction
            $conn->commit();
            
            // Vider le panier
            $_SESSION['panier'] = [];
            
            $message = '<div class="success">✅ Commande validée avec succès !<br>Numéro de commande : <strong>#' . $orderId . '</strong><br>Un email de confirmation a été envoyé à ' . htmlspecialchars($email) . '</div>';
        } catch (Exception $e) {
            $conn->rollBack();
            $message = '<div class="error">❌ Erreur lors de la commande : ' . $e->getMessage() . '</div>';
        }
    } else {
        $message = '<div class="error">❌ Veuillez remplir tous les champs du formulaire.</div>';
    }
}
?>

<div class="container">
    <h2>📝 Finaliser ma commande</h2>
    
    <?php echo $message; ?>
    
    <?php if (empty($message) || strpos($message, 'error') !== false): ?>
        <form method="post" class="order-form">
            <div class="form-group">
                <label for="nom">Nom complet *</label>
                <input type="text" id="nom" name="nom" required 
                       value="<?php echo htmlspecialchars($user['username']); ?>">
            </div>
            
            <div class="form-group">
                <label for="email">Email *</label>
                <input type="email" id="email" name="email" required 
                       value="<?php echo htmlspecialchars($user['email']); ?>">
            </div>
            
            <div class="form-group">
                <label for="adresse">Adresse de livraison *</label>
                <textarea id="adresse" name="adresse" rows="4" required placeholder="12 Rue de la Musique&#10;75001 Paris"></textarea>
            </div>
            
            <button type="submit" class="btn-primary">✅ Valider ma commande</button>
            <a href="panier.php" class="btn-secondary">← Retour au panier</a>
        </form>
    <?php else: ?>
        <div style="text-align: center; margin-top: 30px;">
            <a href="index.php" class="btn-primary">🎵 Retour à la boutique</a>
        </div>
    <?php endif; ?>
</div>

<?php require_once '../includes/footer.php'; ?>