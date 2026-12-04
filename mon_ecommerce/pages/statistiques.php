<?php
require_once '../config/database.php';
require_once '../includes/header.php';

$conn = getConnection();

// Nombre de vinyles
$stmt = $conn->query("SELECT COUNT(*) FROM products");
$totalProducts = $stmt->fetchColumn();

// Nombre d'utilisateurs
$stmt = $conn->query("SELECT COUNT(*) FROM users");
$totalUsers = $stmt->fetchColumn();

// Nombre de commandes
$stmt = $conn->query("SELECT COUNT(*) FROM orders");
$totalOrders = $stmt->fetchColumn();

// Chiffre d'affaires
$stmt = $conn->query("SELECT SUM(total) FROM orders");
$totalRevenue = $stmt->fetchColumn();

// Vinyle le plus vendu
$query = "
SELECT products.name, SUM(order_items.quantity) AS ventes
FROM order_items
INNER JOIN products ON order_items.product_id = products.id
GROUP BY products.id
ORDER BY ventes DESC
LIMIT 1
";

$stmt = $conn->prepare($query);
$stmt->execute();
$bestSeller = $stmt->fetch(PDO::FETCH_ASSOC);
?>

<div class="container">
    <h2>📊 Tableau de bord</h2>

    <div class="stats-grid">

        <div class="stat-card">
            <h3><?php echo $totalProducts; ?></h3>
            <p>📀 Vinyles</p>
        </div>

        <div class="stat-card">
            <h3><?php echo $totalUsers; ?></h3>
            <p>👤 Utilisateurs</p>
        </div>

        <div class="stat-card">
            <h3><?php echo $totalOrders; ?></h3>
            <p>📦 Commandes</p>
        </div>

        <div class="stat-card">
            <h3>
                <?php
                echo number_format($totalRevenue ?? 0, 2, ',', ' ');
                ?> €
            </h3>
            <p>💰 Chiffre d'affaires</p>
        </div>

        <div class="stat-card">
            <h3>
                <?php
                if ($bestSeller) {
                    echo htmlspecialchars($bestSeller['name']);
                } else {
                    echo "Aucune vente";
                }
                ?>
            </h3>
            <p>🏆 Vinyle le plus vendu</p>
        </div>

    </div>
</div>

<?php require_once '../includes/footer.php'; ?>