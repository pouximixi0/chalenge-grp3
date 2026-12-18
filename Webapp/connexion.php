<?php
require "includes/bdd.php";

if (isset($_SESSION["id_parent"])) {
  header("Location: profil.php");
  exit;
}

$mode = "connexion";
if (isset($_GET["mode"])) {
  $mode = $_GET["mode"];
}
$erreur = "";
$prenom = "";
$nom = "";
$email = "";

if (isset($_POST["connexion"])) {
  $requete = $bdd->prepare("SELECT * FROM parent WHERE email = ?");
  $requete->execute([$_POST["email"]]);
  $res = $requete->fetch();

  if ($res && password_verify($_POST["mot_de_passe"], $res["mot_de_passe"])) {
    $_SESSION["id_parent"] = $res["id"];
    header("Location: index.php");
    exit;
  }

  $erreur = "Adresse e-mail ou mot de passe incorrect.";
}

if (isset($_POST["inscription"])) {
  $mode = "inscription";
  $prenom = $_POST["prenom"];
  $nom = $_POST["nom"];
  $email = $_POST["email"];

  $requete = $bdd->prepare("SELECT id FROM parent WHERE email = ?");
  $requete->execute([$email]);

  if ($requete->fetch()) {
    $erreur = "Un compte existe déjà avec cette adresse e-mail.";
  } elseif ($_POST["mot_de_passe"] != $_POST["confirmation"]) {
    $erreur = "Les deux mots de passe ne sont pas identiques.";
  } else {
    $mdp = password_hash($_POST["mot_de_passe"], PASSWORD_DEFAULT);
    $requete = $bdd->prepare("INSERT INTO parent (prenom, nom, email, mot_de_passe) VALUES (?, ?, ?, ?)");
    $requete->execute([$prenom, $nom, $email, $mdp]);

    $_SESSION["id_parent"] = $bdd->lastInsertId();
    header("Location: profil.php");
    exit;
  }
}

$titre = "Connexion";
$page = "connexion";
$css = "connexion.css";
include "includes/header.php";
?>

    <section class="connexion">
      <div class="connexion-content">
        <div class="connexion-texte">
          <span class="eyebrow">Espace parents</span>
          <h1>Un seul compte pour toute la famille.</h1>
          <p>
            Ajoutez vos enfants, écrivez une lettre par enfant et suivez chaque
            cadeau. Vous seul voyez les lettres de vos enfants.
          </p>
        </div>

        <div class="connexion-card">
          <div class="onglets">
            <a href="connexion.php" class="<?php if ($mode == "connexion") echo "active"; ?>">Connexion</a>
            <a href="connexion.php?mode=inscription" class="<?php if ($mode == "inscription") echo "active"; ?>">Créer un compte</a>
          </div>

          <?php if ($erreur != "") { ?>
            <p class="message-erreur"><?= $erreur ?></p>
          <?php } ?>

          <?php if ($mode == "inscription") { ?>
            <form method="post" action="connexion.php?mode=inscription">
              <div class="deux-champs">
                <div class="champ">
                  <label for="prenom">Prénom</label>
                  <input type="text" id="prenom" name="prenom" value="<?= htmlspecialchars($prenom) ?>" required />
                </div>
                <div class="champ">
                  <label for="nom">Nom</label>
                  <input type="text" id="nom" name="nom" value="<?= htmlspecialchars($nom) ?>" required />
                </div>
              </div>
              <div class="champ">
                <label for="email">Adresse e-mail</label>
                <input type="email" id="email" name="email" placeholder="parent@exemple.fr" value="<?= htmlspecialchars($email) ?>" required />
              </div>
              <div class="champ">
                <label for="mot_de_passe">Mot de passe</label>
                <input type="password" id="mot_de_passe" name="mot_de_passe" required />
              </div>
              <div class="champ">
                <label for="confirmation">Confirmer le mot de passe</label>
                <input type="password" id="confirmation" name="confirmation" required />
              </div>
              <button type="submit" name="inscription" class="btn btn-rouge btn-large">Créer mon compte</button>
            </form>
          <?php } else { ?>
            <form method="post" action="connexion.php">
              <div class="champ">
                <label for="email">Adresse e-mail</label>
                <input type="email" id="email" name="email" placeholder="parent@exemple.fr" required />
              </div>
              <div class="champ">
                <div class="label-ligne">
                  <label for="mot_de_passe">Mot de passe</label>
                  <a href="mot-de-passe-oublie.php" class="lien-rouge">Mot de passe oublié ?</a>
                </div>
                <input type="password" id="mot_de_passe" name="mot_de_passe" required />
              </div>
              <button type="submit" name="connexion" class="btn btn-rouge btn-large">Se connecter</button>
            </form>
          <?php } ?>
        </div>
      </div>
      <img src="img/assets-noel/flocon.svg" alt="" class="flocon" style="top: 40px; left: 5%" />
      <img src="img/assets-noel/flocon.svg" alt="" class="flocon" style="top: 300px; left: 48%" />
      <img src="img/assets-noel/flocon.svg" alt="" class="flocon" style="top: 90px; left: 92%" />
      <img src="img/assets-noel/sapins-colline.svg" alt="" class="sapins" />
    </section>
  </body>
</html>
