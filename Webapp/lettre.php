<?php
require "includes/bdd.php";
verifierConnexion();

function echangerRang($bdd, $idLettre, $rang1, $rang2)
{
    $req = $bdd->prepare("UPDATE lettre_jouet SET rang = ? WHERE id_lettre = ? AND rang = ?");
    $req->execute([0, $idLettre, $rang1]);
    $req->execute([$rang1, $idLettre, $rang2]);
    $req->execute([$rang2, $idLettre, 0]);
}

$enfants = listeEnfants($bdd);
$enfant = choisirEnfant($enfants);
$erreur = "";

if ($enfant) {
  $lettre = recupererLettre($bdd, $enfant["id"]);
  $jouets = jouetsLettre($bdd, $lettre["id"]);
}

if (isset($_POST["message"]) && $enfant && $lettre["envoyee"] == 0) {
  $message = trim($_POST["message"]);
  $requete = $bdd->prepare("UPDATE lettre SET message = ? WHERE id = ?");
  $requete->execute([$message, $lettre["id"]]);

  if (isset($_POST["monter"])) {
    $rang = $_POST["monter"];
    echangerRang($bdd, $lettre["id"], $rang, $rang - 1);
  }

  if (isset($_POST["descendre"])) {
    $rang = $_POST["descendre"];
    echangerRang($bdd, $lettre["id"], $rang, $rang + 1);
  }

  if (isset($_POST["retirer"])) {
    $res = $bdd->prepare("DELETE FROM lettre_jouet WHERE id_lettre = ? AND rang = ?");
    $res->execute([$lettre["id"], $_POST["retirer"]]);
    $res = $bdd->prepare("UPDATE lettre_jouet SET rang = rang - 1 WHERE id_lettre = ? AND rang > ?");
    $res->execute([$lettre["id"], $_POST["retirer"]]);
  }

  if (isset($_POST["envoyer"])) {
    if (count($jouets) == 0) {
      $erreur = "Ajoutez au moins un jouet avant d'envoyer la lettre.";
    } elseif ($message == "") {
      $erreur = "Écrivez un petit message au Père Noël avant d'envoyer la lettre.";
    } else {
      $requete = $bdd->prepare("UPDATE lettre SET envoyee = 1, date_envoi = NOW() WHERE id = ?");
      $requete->execute([$lettre["id"]]);
      header("Location: suivi.php");
      exit;
    }
  }

  if ($erreur == "") {
    header("Location: lettre.php");
    exit;
  }

  $lettre["message"] = $message;
}

$titre = "Ma lettre";
$page = "lettre";
$css = "lettre.css";
include "includes/header.php";
?>

    <main class="page">
      <div class="page-top">
        <div>
          <span class="eyebrow eyebrow-rouge">Lettre <?= date("Y") ?></span>
          <h1>Écrire au Père Noël</h1>
        </div>

        <?php if (count($enfants) > 1) { ?>
          <div class="onglets">
            <?php foreach ($enfants as $e) { ?>
              <a href="lettre.php?enfant=<?= $e["id"] ?>" class="<?php if ($e["id"] == $enfant["id"]) echo "active"; ?>">
                <?= htmlspecialchars($e["prenom"]) ?> · <?= calculerAge($e["date_naissance"]) ?> ans
              </a>
            <?php } ?>
          </div>
        <?php } ?>
      </div>

      <?php if (!$enfant) { ?>
        <div class="card">
          <p>Vous n'avez pas encore ajouté d'enfant.</p>
          <a href="profil.php" class="btn btn-sombre">Ajouter un enfant</a>
        </div>
      <?php } else { ?>
        <?php if ($erreur != "") { ?>
          <p class="message-erreur"><?= $erreur ?></p>
        <?php } ?>

        <form method="post" class="lettre-layout">
          <div class="papier">
            <img src="img/assets-noel/timbre.svg" alt="" class="timbre" />
            <h2 class="mannuscrit">Cher Père Noël,</h2>
            <?php if ($lettre["envoyee"] == 1) { ?>
              <p class="mannuscrit texte-lettre"><?= nl2br(htmlspecialchars($lettre["message"])) ?></p>
            <?php } else { ?>
              <textarea name="message" class="mannuscrit" placeholder="Écris ton message ici..."><?= htmlspecialchars($lettre["message"]) ?></textarea>
            <?php } ?>
            <p class="mannuscrit signature"><?= htmlspecialchars($enfant["prenom"]) ?></p>
          </div>

          <div class="cote">
            <div class="card">
              <div class="liste-top">
                <h3>Ma liste de jouets</h3>
                <span><?= count($jouets) ?> / 5</span>
              </div>
              <p class="petit">Classés par ordre de préférence.</p>

              <?php for ($i = 0; $i < count($jouets); $i++) { ?>
                <div class="jouet-ligne">
                  <span class="numero <?php if ($i == 0) echo "numero-rouge"; ?>"><?= $i + 1 ?></span>
                  <span class="jouet-nom"><?= htmlspecialchars($jouets[$i]["nom"]) ?></span>
                  <?php if ($lettre["envoyee"] == 0) { ?>
                    <?php if ($i > 0) { ?>
                      <button type="submit" name="monter" value="<?= $jouets[$i]["rang"] ?>" class="petit-bouton"><img src="img/assets-noel/icone-fleche-haut.svg" alt="Monter" /></button>
                    <?php } ?>
                    <?php if ($i < count($jouets) - 1) { ?>
                      <button type="submit" name="descendre" value="<?= $jouets[$i]["rang"] ?>" class="petit-bouton"><img src="img/assets-noel/icone-fleche-bas.svg" alt="Descendre" /></button>
                    <?php } ?>
                    <button type="submit" name="retirer" value="<?= $jouets[$i]["rang"] ?>" class="petit-bouton"><img src="img/assets-noel/icone-croix.svg" alt="Retirer" /></button>
                  <?php } ?>
                </div>
              <?php } ?>

              <?php if ($lettre["envoyee"] == 0) { ?>
                <?php for ($i = count($jouets); $i < 5; $i++) { ?>
                  <a href="catalogue.php" class="jouet-ligne jouet-vide">
                    <span class="numero numero-vide"><?= $i + 1 ?></span>
                    Ajouter un jouet du catalogue
                  </a>
                <?php } ?>
              <?php } ?>
            </div>

            <?php if ($lettre["envoyee"] == 1) { ?>
              <p class="message-ok">
                Lettre envoyée le <?= date("d/m/Y", strtotime($lettre["date_envoi"])) ?>, elle n'est plus modifiable.
              </p>
              <a href="suivi.php" class="btn btn-rouge">Voir le suivi</a>
            <?php } else { ?>
              <p class="avertissement">
                <img src="img/assets-noel/icone-alerte.svg" alt="" />
                Une fois envoyée, la lettre ne pourra plus être modifiée. Une seule lettre par enfant et par an.
              </p>
              <div class="boutons">
                <button type="submit" name="enregistrer" class="btn btn-blanc">Enregistrer le brouillon</button>
                <button type="submit" name="envoyer" class="btn btn-rouge" onclick="return confirm('Envoyer la lettre au Père Noël ?')">Envoyer au Père Noël</button>
              </div>
            <?php } ?>
          </div>
        </form>
      <?php } ?>
    </main>

<?php include "includes/footer.php"; ?>
