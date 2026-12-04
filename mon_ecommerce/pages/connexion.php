<?php
require_once '../config/database.php';
require_once '../includes/header.php';

$message = '';

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $username = trim($_POST['username'] ?? '');
    $password = $_POST['password'] ?? '';
    
    if (empty($username) || empty($password)) {
        $message = '<div class="error">❌ Tous les champs sont obligatoires.</div>';
    } else {
        try {
            $conn = getConnection();
            
            // Chercher l'utilisateur
            $query = "SELECT id, username, email, password FROM users WHERE username = ? OR email = ?";
            $stmt = $conn->prepare($query);
            $stmt->execute([$username, $username]);
            $user = $stmt->fetch(PDO::FETCH_ASSOC);
            
            if ($user && password_verify($password, $user['password'])) {
                // Connexion réussie
                $_SESSION['user_id'] = $user['id'];
                $_SESSION['username'] = $user['username'];
                $_SESSION['email'] = $user['email'];
                
                // Redirection vers la page d'accueil
                header('Location: index.php');
                exit;
            } else {
                $message = '<div class="error">❌ Nom d\'utilisateur ou mot de passe incorrect.</div>';
            }
        } catch (Exception $e) {
            $message = '<div class="error">❌ Erreur : ' . $e->getMessage() . '</div>';
        }
    }
}
?>

<div class="container">
    <h2>🔐 Se connecter</h2>
    
    <?php echo $message; ?>
    
    <form method="post" class="order-form">
        <div class="form-group">
            <label for="username">Nom d'utilisateur ou Email *</label>
            <input type="text" id="username" name="username" required 
                   placeholder="John_Doe ou john@example.com"
                   value="<?php echo htmlspecialchars($_POST['username'] ?? ''); ?>">
        </div>
        
        <div class="form-group">
            <label for="password">Mot de passe *</label>
            <input type="password" id="password" name="password" required 
                   placeholder="••••••••">
        </div>
        
        <button type="submit" class="btn-primary">🔓 Se connecter</button>
        <a href="inscription.php" class="btn-secondary">Pas encore de compte ? S'inscrire</a>
    </form>
</div>

<?php require_once '../includes/footer.php'; ?>