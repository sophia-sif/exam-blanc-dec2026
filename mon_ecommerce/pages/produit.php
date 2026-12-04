<?php
require_once '../config/database.php';
require_once '../includes/header.php';

if (!isset($_GET['id']) || !is_numeric($_GET['id'])) {
    header('Location: index.php');
    exit;
}

$conn = getConnection();
$query = "SELECT * FROM products WHERE id = :id";
$stmt = $conn->prepare($query);
$stmt->bindParam(':id', $_GET['id'], PDO::PARAM_INT);
$stmt->execute();
$product = $stmt->fetch(PDO::FETCH_ASSOC);

if (!$product) {
    header('Location: index.php');
    exit;
}
?>

<div class="container">
    <div class="product-detail">
        <div class="product-image">
            <img src="../images/<?php echo htmlspecialchars($product['image']); ?>" 
                 alt="<?php echo htmlspecialchars($product['name']); ?>"
                 onerror="this.src='../images/placeholder.jpg'">
        </div>
        
        <div class="product-info">
            <h2><?php echo htmlspecialchars($product['name']); ?></h2>
            <p class="artist-large">Par <?php echo htmlspecialchars($product['artist']); ?></p>
            <p class="vinyl-details">
                <strong>Genre :</strong> <?php echo htmlspecialchars($product['genre']); ?><br>
                <strong>Année :</strong> <?php echo $product['year']; ?>
            </p>
            <p class="price-large"><?php echo number_format($product['price'], 2); ?> €</p>
            <p><?php echo nl2br(htmlspecialchars($product['description'])); ?></p>
            <p><strong>Stock disponible :</strong> <?php echo $product['stock']; ?> vinyle(s)</p>
            
            <?php if ($product['stock'] > 0): ?>
                <form method="get" action="panier.php">
                    <input type="hidden" name="action" value="ajouter">
                    <input type="hidden" name="id" value="<?php echo $product['id']; ?>">
                    <label for="quantite">Quantité :</label>
                    <input type="number" name="quantite" id="quantite" value="1" min="1" max="<?php echo $product['stock']; ?>">
                    <button type="submit" class="btn-add">🛒 Ajouter au panier</button>
                </form>
            <?php else: ?>
                <p class="out-of-stock">❌ Vinyle épuisé</p>
            <?php endif; ?>
            
            <a href="index.php" class="btn-back">← Retour à la collection</a>
        </div>
    </div>
</div>

<?php require_once '../includes/footer.php'; ?>