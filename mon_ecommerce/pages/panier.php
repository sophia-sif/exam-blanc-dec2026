<?php
require_once '../config/database.php';
require_once '../includes/header.php';

$conn = getConnection();

// Gestion des actions sur le panier
if (isset($_GET['action'])) {
    $action = $_GET['action'];
    
    // Ajouter un produit
    if ($action === 'ajouter' && isset($_GET['id'])) {
        $id = (int)$_GET['id'];
        $quantite = isset($_GET['quantite']) ? (int)$_GET['quantite'] : 1;
        
        if (!isset($_SESSION['panier'][$id])) {
            $_SESSION['panier'][$id] = 0;
        }
        $_SESSION['panier'][$id] += $quantite;
        
        header('Location: panier.php');
        exit;
    }
    
    // Modifier la quantité
    if ($action === 'modifier' && isset($_GET['id']) && isset($_GET['quantite'])) {
        $id = (int)$_GET['id'];
        $quantite = (int)$_GET['quantite'];
        
        if ($quantite > 0) {
            $_SESSION['panier'][$id] = $quantite;
        } else {
            unset($_SESSION['panier'][$id]);
        }
        
        header('Location: panier.php');
        exit;
    }
    
    // Retirer un produit
    if ($action === 'retirer' && isset($_GET['id'])) {
        $id = (int)$_GET['id'];
        unset($_SESSION['panier'][$id]);
        
        header('Location: panier.php');
        exit;
    }
    
    // Vider le panier
    if ($action === 'vider') {
        $_SESSION['panier'] = [];
        header('Location: panier.php');
        exit;
    }
}

// Récupérer les détails des produits dans le panier
$produitspanier = [];
$total = 0;

if (!empty($_SESSION['panier'])) {
    $ids = array_keys($_SESSION['panier']);
    $placeholders = implode(',', array_fill(0, count($ids), '?'));
    
    $query = "SELECT * FROM products WHERE id IN ($placeholders)";
    $stmt = $conn->prepare($query);
    $stmt->execute($ids);
    $produitspanier = $stmt->fetchAll(PDO::FETCH_ASSOC);
}
?>

<div class="container">
    <h2>🛒 Mon Panier</h2>
    
    <?php if (empty($produitspanier)): ?>
        <div style="text-align: center; padding: 50px;">
            <p style="font-size: 20px; margin-bottom: 20px;">Votre panier est vide.</p>
            <a href="index.php" class="btn-primary">Découvrir nos vinyles</a>
        </div>
    <?php else: ?>
        <table class="cart-table">
            <thead>
                <tr>
                    <th>Vinyle</th>
                    <th>Artiste</th>
                    <th>Prix unitaire</th>
                    <th>Quantité</th>
                    <th>Sous-total</th>
                    <th>Action</th>
                </tr>
            </thead>
            <tbody>
                <?php foreach ($produitspanier as $produit): ?>
                    <?php
                    $quantite = $_SESSION['panier'][$produit['id']];
                    $soustotal = $produit['price'] * $quantite;
                    $total += $soustotal;
                    ?>
                    <tr>
                        <td><?php echo htmlspecialchars($produit['name']); ?></td>
                        <td><?php echo htmlspecialchars($produit['artist']); ?></td>
                        <td><?php echo number_format($produit['price'], 2); ?> €</td>
                        <td>
                            <div style="display: flex; align-items: center; gap: 10px;">
                                <button onclick="modifierQuantite(<?php echo $produit['id']; ?>, -1)" class="btn-qty">-</button>
                                <input type="number" 
                                       id="qty-<?php echo $produit['id']; ?>" 
                                       value="<?php echo $quantite; ?>" 
                                       min="1" 
                                       max="<?php echo $produit['stock']; ?>"
                                       onchange="updateQuantite(<?php echo $produit['id']; ?>)"
                                       style="width: 60px; text-align: center; padding: 5px; border: 2px solid #e94560; border-radius: 5px; background: rgba(255,255,255,0.1); color: white;">
                                <button onclick="modifierQuantite(<?php echo $produit['id']; ?>, 1)" class="btn-qty">+</button>
                            </div>
                        </td>
                        <td><?php echo number_format($soustotal, 2); ?> €</td>
                        <td>
                            <a href="panier.php?action=retirer&id=<?php echo $produit['id']; ?>" 
                               class="btn-remove"
                               onclick="return confirm('Retirer ce vinyle du panier ?')">
                                🗑️ Retirer
                            </a>
                        </td>
                    </tr>
                <?php endforeach; ?>
            </tbody>
            <tfoot>
                <tr>
                    <td colspan="4"><strong>Total</strong></td>
                    <td><strong><?php echo number_format($total, 2); ?> €</strong></td>
                    <td></td>
                </tr>
            </tfoot>
        </table>
        
        <div class="cart-actions">
            <a href="index.php" class="btn-secondary">Continuer mes achats</a>
            <a href="panier.php?action=vider" class="btn-danger" onclick="return confirm('Vider le panier ?')">🗑️ Vider le panier</a>
            <a href="commander.php" class="btn-primary">✅ Valider la commande</a>
        </div>
    <?php endif; ?>
</div>

<script>
function modifierQuantite(productId, change) {
    const input = document.getElementById('qty-' + productId);
    let newQty = parseInt(input.value) + change;
    if (newQty < 1) newQty = 1;
    if (newQty > parseInt(input.max)) newQty = parseInt(input.max);
    input.value = newQty;
    updateQuantite(productId);
}

function updateQuantite(productId) {
    const input = document.getElementById('qty-' + productId);
    const qty = input.value;
    window.location.href = 'panier.php?action=modifier&id=' + productId + '&quantite=' + qty;
}
</script>

<style>
.btn-qty {
    background: #e94560;
    color: white;
    border: none;
    width: 30px;
    height: 30px;
    border-radius: 5px;
    cursor: pointer;
    font-weight: bold;
    font-size: 16px;
}
.btn-qty:hover {
    background: #ff6b6b;
}
</style>

<?php require_once '../includes/footer.php'; ?>