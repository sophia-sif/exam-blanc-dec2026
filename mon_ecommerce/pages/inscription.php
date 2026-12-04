<?php
require_once '../config/database.php';
require_once '../includes/header.php';

$message = '';

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $username = trim($_POST['username'] ?? '');
    $email = trim($_POST['email'] ?? '');
    $password = $_POST['password'] ?? '';
    $confirm_password = $_POST['confirm_password'] ?? '';
    
    // Validation
    if (empty($username) || empty($email) || empty($password)) {
        $message = '<div class="error">❌ Tous les champs sont obligatoires.</div>';
    } elseif (strlen($username) < 3) {
        $message = '<div class="error">❌ Le nom d\'utilisateur doit contenir au moins 3 caractères.</div>';
    } elseif (!filter_var($email, FILTER_VALIDATE_EMAIL)) {
        $message = '<div class="error">❌ Email invalide.</div>';
    } elseif (strlen($password) < 6) {
        $message = '<div class="error">❌ Le mot de passe doit contenir au moins 6 caractères.</div>';
    } elseif ($password !== $confirm_password) {
        $message = '<div class="error">❌ Les mots de passe ne correspondent pas.</div>';
    } else {
        try {
            $conn = getConnection();
            
            // Vérifier si l'utilisateur existe déjà
            $query = "SELECT id FROM users WHERE username = ? OR email = ?";
            $stmt = $conn->prepare($query);
            $stmt->execute([$username, $email]);
            
            if ($stmt->fetch()) {
                $message = '<div class="error">❌ Ce nom d\'utilisateur ou cet email existe déjà.</div>';
            } else {
                // Hasher le mot de passe
                $password_hash = password_hash($password, PASSWORD_DEFAULT);
                
                // Insérer l'utilisateur
                $query = "INSERT INTO users (username, email, password) VALUES (?, ?, ?)";
                $stmt = $conn->prepare($query);
                $stmt->execute([$username, $email, $password_hash]);
                
                $message = '<div class="success">✅ Inscription réussie ! Vous pouvez maintenant vous connecter.</div>';
            }
        } catch (Exception $e) {
            $message = '<div class="error">❌ Erreur : ' . $e->getMessage() . '</div>';
        }
    }
}
?>

<div class="container">
    <h2>📝 Créer un compte</h2>
    
    <?php echo $message; ?>
    
    <form method="post" class="order-form">
        <div class="form-group">
            <label for="username">Nom d'utilisateur *</label>
            <input type="text" id="username" name="username" required 
                   placeholder="John_Doe" 
                   value="<?php echo htmlspecialchars($_POST['username'] ?? ''); ?>">
        </div>
        
        <div class="form-group">
            <label for="email">Email *</label>
            <input type="email" id="email" name="email" required 
                   placeholder="john@example.com"
                   value="<?php echo htmlspecialchars($_POST['email'] ?? ''); ?>">
        </div>
        
        <div class="form-group">
            <label for="password">Mot de passe * (min. 6 caractères)</label>
            <input type="password" id="password" name="password" required 
                   placeholder="••••••••">
        </div>
        
        <div class="form-group">
            <label for="confirm_password">Confirmer le mot de passe *</label>
            <input type="password" id="confirm_password" name="confirm_password" required 
                   placeholder="••••••••">
        </div>
        
        <button type="submit" class="btn-primary">✅ S'inscrire</button>
        <a href="connexion.php" class="btn-secondary">Déjà un compte ? Se connecter</a>
    </form>
</div>

<?php require_once '../includes/footer.php'; ?>