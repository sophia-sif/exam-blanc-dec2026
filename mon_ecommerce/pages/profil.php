<?php
require_once '../config/database.php';
require_once '../includes/header.php';

// Rediriger si pas connecté
if (!isset($_SESSION['user_id'])) {
    header('Location: connexion.php');
    exit;
}

$conn = getConnection();
$message = '';

// Récupérer les infos actuelles
$query = "SELECT username, email FROM users WHERE id = ?";
$stmt = $conn->prepare($query);
$stmt->execute([$_SESSION['user_id']]);
$user = $stmt->fetch(PDO::FETCH_ASSOC);

// Traitement du formulaire
if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $username = trim($_POST['username'] ?? '');
    $email = trim($_POST['email'] ?? '');
    $current_password = $_POST['current_password'] ?? '';
    $new_password = $_POST['new_password'] ?? '';
    $confirm_password = $_POST['confirm_password'] ?? '';
    
    // Validation
    if (empty($username) || empty($email)) {
        $message = '<div class="error">❌ Le nom d\'utilisateur et l\'email sont obligatoires.</div>';
    } elseif (strlen($username) < 3) {
        $message = '<div class="error">❌ Le nom d\'utilisateur doit contenir au moins 3 caractères.</div>';
    } elseif (!filter_var($email, FILTER_VALIDATE_EMAIL)) {
        $message = '<div class="error">❌ Email invalide.</div>';
    } else {
        try {
            // Vérifier si username/email existe déjà (sauf pour l'utilisateur actuel)
            $query = "SELECT id FROM users WHERE (username = ? OR email = ?) AND id != ?";
            $stmt = $conn->prepare($query);
            $stmt->execute([$username, $email, $_SESSION['user_id']]);
            
            if ($stmt->fetch()) {
                $message = '<div class="error">❌ Ce nom d\'utilisateur ou cet email est déjà utilisé.</div>';
            } else {
                // Si changement de mot de passe
                if (!empty($new_password)) {
                    // Vérifier le mot de passe actuel
                    $query = "SELECT password FROM users WHERE id = ?";
                    $stmt = $conn->prepare($query);
                    $stmt->execute([$_SESSION['user_id']]);
                    $userPass = $stmt->fetch(PDO::FETCH_ASSOC);
                    
                    if (!password_verify($current_password, $userPass['password'])) {
                        $message = '<div class="error">❌ Mot de passe actuel incorrect.</div>';
                    } elseif (strlen($new_password) < 6) {
                        $message = '<div class="error">❌ Le nouveau mot de passe doit contenir au moins 6 caractères.</div>';
                    } elseif ($new_password !== $confirm_password) {
                        $message = '<div class="error">❌ Les nouveaux mots de passe ne correspondent pas.</div>';
                    } else {
                        // Mettre à jour avec nouveau mot de passe
                        $password_hash = password_hash($new_password, PASSWORD_DEFAULT);
                        $query = "UPDATE users SET username = ?, email = ?, password = ? WHERE id = ?";
                        $stmt = $conn->prepare($query);
                        $stmt->execute([$username, $email, $password_hash, $_SESSION['user_id']]);
                        
                        $_SESSION['username'] = $username;
                        $_SESSION['email'] = $email;
                        
                        $message = '<div class="success">✅ Profil et mot de passe mis à jour avec succès !</div>';
                    }
                } else {
                    // Mettre à jour sans changer le mot de passe
                    $query = "UPDATE users SET username = ?, email = ? WHERE id = ?";
                    $stmt = $conn->prepare($query);
                    $stmt->execute([$username, $email, $_SESSION['user_id']]);
                    
                    $_SESSION['username'] = $username;
                    $_SESSION['email'] = $email;
                    
                    $message = '<div class="success">✅ Profil mis à jour avec succès !</div>';
                }
            }
        } catch (Exception $e) {
            $message = '<div class="error">❌ Erreur : ' . $e->getMessage() . '</div>';
        }
    }
}
?>

<div class="container">
    <h2>👤 Mon Profil</h2>
    
    <?php echo $message; ?>
    
    <form method="post" class="order-form">
        <h3 style="color: #e94560; margin-bottom: 20px;">📝 Informations du compte</h3>
        
        <div class="form-group">
            <label for="username">Nom d'utilisateur *</label>
            <input type="text" id="username" name="username" required 
                   value="<?php echo htmlspecialchars($user['username']); ?>">
        </div>
        
        <div class="form-group">
            <label for="email">Email *</label>
            <input type="email" id="email" name="email" required 
                   value="<?php echo htmlspecialchars($user['email']); ?>">
        </div>
        
        <hr style="border: 1px solid rgba(233, 69, 96, 0.3); margin: 30px 0;">
        
        <h3 style="color: #e94560; margin-bottom: 20px;">🔐 Changer le mot de passe (optionnel)</h3>
        <p style="color: #ccc; margin-bottom: 15px; font-size: 14px;">
            Laissez vide si vous ne souhaitez pas changer votre mot de passe.
        </p>
        
        <div class="form-group">
            <label for="current_password">Mot de passe actuel</label>
            <input type="password" id="current_password" name="current_password" 
                   placeholder="••••••••">
        </div>
        
        <div class="form-group">
            <label for="new_password">Nouveau mot de passe (min. 6 caractères)</label>
            <input type="password" id="new_password" name="new_password" 
                   placeholder="••••••••">
        </div>
        
        <div class="form-group">
            <label for="confirm_password">Confirmer le nouveau mot de passe</label>
            <input type="password" id="confirm_password" name="confirm_password" 
                   placeholder="••••••••">
        </div>
        
        <button type="submit" class="btn-primary">✅ Enregistrer les modifications</button>
        <a href="index.php" class="btn-secondary">← Retour à l'accueil</a>
    </form>
</div>

<?php require_once '../includes/footer.php'; ?>