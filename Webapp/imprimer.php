<?php
require "includes/bdd.php";
verifierConnexion();

$enfant = choisirEnfant(listeEnfants($bdd));
if (!$enfant) {
  header("Location: profil.php");
  exit;
}

$lettre = recupererLettre($bdd, $enfant["id"]);
if ($lettre["envoyee"] == 0) {
  header("Location: lettre.php");
  exit;
}

$jouets = jouetsLettre($bdd, $lettre["id"]);
?>
<!doctype html>
<html lang="fr">
  <head>
    <meta charset="UTF-8" />
    <title>Lettre de <?= htmlspecialchars($enfant["prenom"]) ?></title>
    <link href="https://fonts.googleapis.com/css2?family=Fraunces:wght@500;700&display=swap" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Caveat:wght@500;700&display=swap" rel="stylesheet" />
    <link href="css/imprimer.css" rel="stylesheet" />
  </head>
  <body onload="window.print()">
    <div class="feuille">
      <p class="date">Pôle Nord, le <?= date("d/m/Y", strtotime($lettre["date_envoi"])) ?></p>
      <h1>Cher Père Noël,</h1>
      <p class="message"><?= nl2br(htmlspecialchars($lettre["message"])) ?></p>

      <h2>Ma liste de jouets</h2>
      <ol>
        <?php foreach ($jouets as $jouet) { ?>
          <li><?= htmlspecialchars($jouet["nom"]) ?></li>
        <?php } ?>
      </ol>

      <p class="signature"><?= htmlspecialchars($enfant["prenom"]) ?></p>
    </div>
  </body>
</html>
