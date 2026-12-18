<?php
require "includes/bdd.php";

$token = "";
if (isset($_GET["token"])) {
  $token = $_GET["token"];
}
$message = "";
$erreur = "";
$lien = "";
$parent = null;

if ($token != "") {
  $requete = $bdd->prepare("SELECT * FROM parent WHERE token = ?");
  $requete->execute([$token]);
  $parent = $requete->fetch();

  if (!$parent) {
    $erreur = "Ce lien n'est plus valable.";
  }
}

if (isset($_POST["email"])) {
  $requete = $bdd->prepare("SELECT * FROM parent WHERE email = ?");
  $requete->execute([$_POST["email"]]);
  $compte = $requete->fetch();

  if ($compte) {
    $nouveauToken = bin2hex(random_bytes(16));
    $requete = $bdd->prepare("UPDATE parent SET token = ? WHERE id = ?");
    $requete->execute([$nouveauToken, $compte["id"]]);

    $lien = "http://" . $_SERVER["HTTP_HOST"] . $_SERVER["PHP_SELF"] . "?token=" . $nouveauToken;
    @mail($compte["email"], "Nouveau mot de passe", "Cliquez sur ce lien pour choisir un nouveau mot de passe :\n" . $lien);
  }

  $message = "Si un compte existe avec cette adresse, un lien vient de vous être envoyé par e-mail.";
}

if (isset($_POST["mot_de_passe"]) && $parent) {
  if ($_POST["mot_de_passe"] != $_POST["confirmation"]) {
    $erreur = "Les deux mots de passe ne sont pas identiques.";
  } else {
    $hash = password_hash($_POST["mot_de_passe"], PASSWORD_DEFAULT);
    $modif = $bdd->prepare("UPDATE parent SET mot_de_passe = ?, token = NULL WHERE id = ?");
    $modif->execute([$hash, $parent["id"]]);
    $message = "Votre mot de passe a bien été changé.";
    $parent = null;
    $token = "";
  }
}

$titre = "Mot de passe oublié";
$page = "connexion";
$css = "connexion.css";
include "includes/header.php";
?>

    <section class="connexion">
      <div class="connexion-content">
        <div class="connexion-texte">
          <span class="eyebrow">Espace parents</span>
          <h1>Mot de passe oublié ?</h1>
          <p>Indiquez votre adresse e-mail, nous vous enverrons un lien pour en choisir un nouveau.</p>
        </div>

        <div class="connexion-card">
          <?php if ($erreur != "") { ?>
            <p class="message-erreur"><?= $erreur ?></p>
          <?php } ?>
          <?php if ($message != "") { ?>
            <p class="message-ok"><?= $message ?></p>
          <?php } ?>
          <?php if ($lien != "" && $_SERVER["SERVER_NAME"] == "localhost") { ?>
            <p class="petit">En local : <a href="<?= $lien ?>" class="lien-rouge">ouvrir le lien</a></p>
          <?php } ?>

          <?php if ($parent) { ?>
            <form method="post">
              <div class="champ">
                <label for="mot_de_passe">Nouveau mot de passe</label>
                <input type="password" id="mot_de_passe" name="mot_de_passe" required />
              </div>
              <div class="champ">
                <label for="confirmation">Confirmer le mot de passe</label>
                <input type="password" id="confirmation" name="confirmation" required />
              </div>
              <button type="submit" class="btn btn-rouge btn-large">Enregistrer</button>
            </form>
          <?php } elseif ($token == "") { ?>
            <form method="post">
              <div class="champ">
                <label for="email">Adresse e-mail</label>
                <input type="email" id="email" name="email" placeholder="parent@exemple.fr" required />
              </div>
              <button type="submit" class="btn btn-rouge btn-large">Recevoir le lien</button>
            </form>
          <?php } ?>

          <p class="petit"><a href="connexion.php" class="lien-rouge">Retour à la connexion</a></p>
        </div>
      </div>
      <img src="img/assets-noel/flocon.svg" alt="" class="flocon" style="top: 40px; left: 5%" />
      <img src="img/assets-noel/flocon.svg" alt="" class="flocon" style="top: 300px; left: 48%" />
      <img src="img/assets-noel/flocon.svg" alt="" class="flocon" style="top: 90px; left: 92%" />
      <img src="img/assets-noel/sapins-colline.svg" alt="" class="sapins" />
    </section>
  </body>
</html>
