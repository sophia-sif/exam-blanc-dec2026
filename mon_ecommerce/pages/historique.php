<?php
require_once '../config/database.php';
require_once '../includes/header.php';

// Rediriger si pas connecté
if (!isset($_SESSION['user_id'])) {
    header('Location: connexion.php');
    exit;
}

$conn = getConnection();

// Récupérer les commandes de l'utilisateur
$query = "SELECT o.id, o.total, o.created_at 
          FROM orders o 
          WHERE o.user_id = ? 
          ORDER BY o.created_at DESC";
$stmt = $conn->prepare($query);
$stmt->execute([$_SESSION['user_id']]);
$orders = $stmt->fetchAll(PDO::FETCH_ASSOC);
?>

<div class="container">
    <h2>📦 Historique de mes commandes</h2>
    
    <?php if (empty($orders)): ?>
        <div style="text-align: center; padding: 50px;">
            <p style="font-size: 20px; margin-bottom: 20px;">Vous n'avez pas encore passé de commande.</p>
            <a href="index.php" class="btn-primary">Découvrir nos vinyles</a>
        </div>
    <?php else: ?>
        <div style="display: grid; gap: 20px;">
            <?php foreach ($orders as $order): ?>
                <?php
                // Récupérer les articles de cette commande
                $query = "SELECT oi.quantity, oi.price, p.name, p.artist, p.image 
                          FROM order_items oi 
                          JOIN products p ON oi.product_id = p.id 
                          WHERE oi.order_id = ?";
                $stmt = $conn->prepare($query);
                $stmt->execute([$order['id']]);
                $items = $stmt->fetchAll(PDO::FETCH_ASSOC);
                ?>
                
                <div class="order-card">
                    <div class="order-header">
                        <div>
                            <h3>Commande #<?php echo $order['id']; ?></h3>
                            <p style="color: #ccc;">
                                📅 <?php echo date('d/m/Y à H:i', strtotime($order['created_at'])); ?>
                            </p>
                        </div>
                        <div style="text-align: right;">
                            <p style="font-size: 24px; color: #e94560; font-weight: bold;">
                                <?php echo number_format($order['total'], 2); ?> €
                            </p>
                            <p style="color: #4ecca3;">✅ Validée</p>
                        </div>
                    </div>
                    
                    <div class="order-items">
                        <?php foreach ($items as $item): ?>
                            <div class="order-item">
                                <img src="../images/<?php echo htmlspecialchars($item['image']); ?>" 
                                     alt="<?php echo htmlspecialchars($item['name']); ?>"
                                     onerror="this.src='../images/placeholder.jpg'">
                                <div class="order-item-info">
                                    <h4><?php echo htmlspecialchars($item['name']); ?></h4>
                                    <p>🎤 <?php echo htmlspecialchars($item['artist']); ?></p>
                                    <p>Quantité : <?php echo $item['quantity']; ?> × <?php echo number_format($item['price'], 2); ?> €</p>
                                </div>
                            </div>
                        <?php endforeach; ?>
                    </div>
                </div>
            <?php endforeach; ?>
        </div>
    <?php endif; ?>
</div>

<style>
.order-card {
    background: rgba(22, 33, 62, 0.9);
    border-radius: 15px;
    padding: 25px;
    box-shadow: 0 8px 20px rgba(233, 69, 96, 0.3);
}

.order-header {
    display: flex;
    justify-content: space-between;
    align-items: start;
    padding-bottom: 20px;
    border-bottom: 2px solid rgba(233, 69, 96, 0.3);
    margin-bottom: 20px;
}

.order-header h3 {
    color: #fff;
    margin-bottom: 5px;
}

.order-items {
    display: grid;
    gap: 15px;
}

.order-item {
    display: flex;
    gap: 15px;
    align-items: center;
    background: rgba(15, 52, 96, 0.3);
    padding: 15px;
    border-radius: 10px;
}

.order-item img {
    width: 80px;
    height: 80px;
    object-fit: cover;
    border-radius: 8px;
    border: 2px solid #e94560;
}

.order-item-info h4 {
    color: #fff;
    margin-bottom: 5px;
}

.order-item-info p {
    color: #ccc;
    font-size: 14px;
    margin: 3px 0;
}
</style>

<?php require_once '../includes/footer.php'; ?>