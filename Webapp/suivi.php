<?php
require "includes/bdd.php";
verifierConnexion();

$enfants = listeEnfants($bdd);
$enfant = choisirEnfant($enfants);

$etapes = ["Lettre reçue", "Validé par le Père Noël", "En fabrication", "Fabriqué", "Emballé", "Dans le traîneau", "Distribué"];
$etapesRefus = ["Lettre reçue", "Refusé par le Père Noël"];

if ($enfant) {
  $lettre = recupererLettre($bdd, $enfant["id"]);
  $jouets = jouetsLettre($bdd, $lettre["id"]);

  $extrait = $lettre["message"];
  if (mb_strlen($extrait) > 80) {
    $extrait = mb_substr($extrait, 0, 80) . "...";
  }
}

$titre = "Suivi";
$page = "suivi";
$css = "suivi.css";
include "includes/header.php";
?>

    <main class="page">
      <div class="page-top">
        <div>
          <span class="eyebrow eyebrow-rouge">Suivi de la lettre</span>
          <?php if ($enfant) { ?>
            <h1>Où en sont les cadeaux de <?= htmlspecialchars($enfant["prenom"]) ?> ?</h1>
            <?php if ($lettre["envoyee"] == 1) { ?>
              <p class="sous-titre">
                Lettre envoyée le <?= date("d/m/Y", strtotime($lettre["date_envoi"])) ?> · chaque jouet avance indépendamment dans l'atelier.
              </p>
            <?php } ?>
          <?php } else { ?>
            <h1>Suivi des cadeaux</h1>
          <?php } ?>
        </div>

        <div class="suivi-actions">
          <?php if (count($enfants) > 1) { ?>
            <div class="onglets">
              <?php foreach ($enfants as $e) { ?>
                <a href="suivi.php?enfant=<?= $e["id"] ?>" class="<?php if ($e["id"] == $enfant["id"]) echo "active"; ?>">
                  <?= htmlspecialchars($e["prenom"]) ?>
                </a>
              <?php } ?>
            </div>
          <?php } ?>
          <?php if ($enfant && $lettre["envoyee"] == 1) { ?>
            <a href="imprimer.php" class="btn btn-blanc" target="_blank"><img src="img/assets-noel/icone-telecharger.svg" alt="" /> Lettre en PDF</a>
          <?php } ?>
        </div>
      </div>

      <?php if (!$enfant) { ?>
        <div class="card">
          <p>Vous n'avez pas encore ajouté d'enfant.</p>
          <a href="profil.php" class="btn btn-sombre">Ajouter un enfant</a>
        </div>
      <?php } elseif ($lettre["envoyee"] == 0) { ?>
        <div class="card">
          <p>La lettre de <?= htmlspecialchars($enfant["prenom"]) ?> n'a pas encore été envoyée au Père Noël.</p>
          <a href="lettre.php" class="btn btn-rouge">Terminer la lettre</a>
        </div>
      <?php } else { ?>
        <div class="card extrait">
          <em>« <?= htmlspecialchars($extrait) ?> »</em>
          <span class="badge badge-bleu"><img src="img/assets-noel/icone-cadenas.svg" alt="" /> Lettre envoyée, non modifiable</span>
        </div>

        <?php foreach ($jouets as $jouet) { ?>
          <?php
          $refus = false;
          $liste = $etapes;
          $couleur = "badge-jaune";
          if ($jouet["etat"] == "Refusé par le Père Noël") {
            $refus = true;
            $liste = $etapesRefus;
            $couleur = "badge-rouge";
          }

          $position = 0;
          for ($i = 0; $i < count($liste); $i++) {
            if ($liste[$i] == $jouet["etat"]) {
              $position = $i;
            }
          }
          if ($position >= 4) {
            $couleur = "badge-vert";
          }
          ?>
          <div class="card jouet-suivi">
            <div class="jouet-top">
              <span class="numero"><?= $jouet["rang"] ?></span>
              <h3><?= htmlspecialchars($jouet["nom"]) ?></h3>
              <span class="badge <?= $couleur ?>"><?= $jouet["etat"] ?></span>
            </div>

            <div class="timeline <?php if ($refus) echo "timeline-refus"; ?>">
              <?php for ($i = 0; $i < count($liste); $i++) { ?>
                <?php
                $classe = "etat";
                if ($i < $position) {
                  $classe = "etat fait";
                }
                if ($i == $position) {
                  $classe = "etat actuel";
                }
                ?>
                <div class="<?= $classe ?>">
                  <span class="rond"></span>
                  <?= $liste[$i] ?>
                </div>
              <?php } ?>
            </div>
          </div>
        <?php } ?>
      <?php } ?>
    </main>

<?php include "includes/footer.php"; ?>
