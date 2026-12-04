<?php
require_once '../config/database.php';
require_once '../includes/header.php';

$conn = getConnection();
$query = "SELECT * FROM products WHERE stock > 0 ORDER BY year DESC";
$stmt = $conn->prepare($query);
$stmt->execute();
$products = $stmt->fetchAll(PDO::FETCH_ASSOC);
?>

<div class="container">
    <h2>🎵 Notre Collection de Vinyles</h2>
    
    <?php if (empty($products)): ?>
        <p style="text-align: center;">Aucun vinyle disponible pour le moment.</p>
    <?php else: ?>
        <div class="products-grid">
            <?php foreach ($products as $product): ?>
                <div class="product-card vinyl-card">
                    <div class="vinyl-cover">
                        <img src="../images/<?php echo htmlspecialchars($product['image']); ?>" 
                             alt="<?php echo htmlspecialchars($product['name']); ?>"
                             onerror="this.src='../images/placeholder.jpg'">
                    </div>
                    
                    <h3><?php echo htmlspecialchars($product['name']); ?></h3>
                    <p class="artist">🎤 <?php echo htmlspecialchars($product['artist']); ?></p>
                    <p class="genre-year">
                        <span class="genre"><?php echo htmlspecialchars($product['genre']); ?></span> • 
                        <span class="year"><?php echo $product['year']; ?></span>
                    </p>
                    <p class="price"><?php echo number_format($product['price'], 2); ?> €</p>
                    <p class="stock">📦 Stock : <?php echo $product['stock']; ?></p>
                    
                    <div class="actions">
                        <a href="produit.php?id=<?php echo $product['id']; ?>" class="btn-details">Détails</a>
                        <a href="panier.php?action=ajouter&id=<?php echo $product['id']; ?>" class="btn-add">Ajouter</a>
                    </div>
                </div>
            <?php endforeach; ?>
        </div>
    <?php endif; ?>
</div>

<?php require_once '../includes/footer.php'; ?>