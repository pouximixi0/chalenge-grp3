<?php
require "includes/bdd.php";
verifierConnexion();

$idParent = $_SESSION["id_parent"];
$erreur = "";
$succes = "";

if (isset($_POST["infos"])) {
  $requete = $bdd->prepare("SELECT id FROM parent WHERE email = ? AND id != ?");
  $requete->execute([$_POST["email"], $idParent]);

  if ($requete->fetch()) {
    $erreur = "Cette adresse e-mail est déjà utilisée.";
  } else {
    $requete = $bdd->prepare("UPDATE parent SET prenom = ?, nom = ?, email = ? WHERE id = ?");
    $requete->execute([$_POST["prenom"], $_POST["nom"], $_POST["email"], $idParent]);
    $succes = "Vos informations ont été enregistrées.";
  }
}

if (isset($_POST["mot_de_passe"])) {
  $req = $bdd->prepare("SELECT mot_de_passe FROM parent WHERE id = ?");
  $req->execute([$idParent]);
  $donnees = $req->fetch();

  if (!password_verify($_POST["ancien"], $donnees["mot_de_passe"])) {
    $erreur = "Le mot de passe actuel est incorrect.";
  } elseif ($_POST["nouveau"] != $_POST["confirmation"]) {
    $erreur = "Les deux nouveaux mots de passe ne sont pas identiques.";
  } else {
    $hash = password_hash($_POST["nouveau"], PASSWORD_DEFAULT);
    $req = $bdd->prepare("UPDATE parent SET mot_de_passe = ? WHERE id = ?");
    $req->execute([$hash, $idParent]);
    $succes = "Votre mot de passe a été mis à jour.";
  }
}

if (isset($_POST["ajouter_enfant"])) {
  $requete = $bdd->prepare("INSERT INTO enfant (id_parent, prenom, nom, date_naissance) VALUES (?, ?, ?, ?)");
  $requete->execute([$idParent, $_POST["prenom_enfant"], $_POST["nom_enfant"], $_POST["date_naissance"]]);
  $succes = "L'enfant a été ajouté.";
}

if (isset($_POST["modifier_enfant"])) {
  $requete = $bdd->prepare("UPDATE enfant SET prenom = ?, nom = ?, date_naissance = ? WHERE id = ? AND id_parent = ?");
  $requete->execute([$_POST["prenom_enfant"], $_POST["nom_enfant"], $_POST["date_naissance"], $_POST["modifier_enfant"], $idParent]);
  $succes = "Les informations de l'enfant ont été modifiées.";
}

$requete = $bdd->prepare("SELECT * FROM parent WHERE id = ?");
$requete->execute([$idParent]);
$parent = $requete->fetch();

$requete = $bdd->prepare("SELECT enfant.*, lettre.envoyee FROM enfant LEFT JOIN lettre ON lettre.id_enfant = enfant.id AND lettre.annee = ? WHERE enfant.id_parent = ? ORDER BY date_naissance");
$requete->execute([date("Y"), $idParent]);
$enfants = $requete->fetchAll();
$modifier = "";
if (isset($_GET["modifier"])) {
  $modifier = $_GET["modifier"];
}
$ajouter = false;
if (isset($_GET["ajouter"])) {
  $ajouter = true;
}

$titre = "Mon compte";
$page = "profil";
$css = "profil.css";
include "includes/header.php";
?>

    <main class="page">
      <div>
        <span class="eyebrow eyebrow-rouge">Mon compte</span>
        <h1>Profil de la famille</h1>
      </div>

      <?php if ($erreur != "") { ?>
        <p class="message-erreur"><?= $erreur ?></p>
      <?php } ?>
      <?php if ($succes != "") { ?>
        <p class="message-ok"><?= $succes ?></p>
      <?php } ?>

      <div class="profil-layout">
        <div class="profil-gauche">
          <form method="post" class="card">
            <h3>Informations du parent</h3>
            <div class="deux-champs">
              <div class="champ">
                <label for="prenom">Prénom</label>
                <input type="text" id="prenom" name="prenom" value="<?= htmlspecialchars($parent["prenom"]) ?>" required />
              </div>
              <div class="champ">
                <label for="nom">Nom</label>
                <input type="text" id="nom" name="nom" value="<?= htmlspecialchars($parent["nom"]) ?>" required />
              </div>
            </div>
            <div class="champ">
              <label for="email">Adresse e-mail</label>
              <input type="email" id="email" name="email" value="<?= htmlspecialchars($parent["email"]) ?>" required />
            </div>
            <div class="droite">
              <button type="submit" name="infos" class="btn btn-sombre">Enregistrer</button>
            </div>
          </form>

          <div class="card">
            <div class="enfants-top">
              <h3>Mes enfants</h3>
              <a href="profil.php?ajouter=1" class="btn btn-blanc-rouge">+ Ajouter un enfant</a>
            </div>

            <?php if (count($enfants) == 0 && !$ajouter) { ?>
              <p class="petit">Ajoutez vos enfants pour pouvoir écrire leur lettre.</p>
            <?php } ?>

            <?php foreach ($enfants as $enfant) { ?>
              <?php if ($modifier == $enfant["id"]) { ?>
                <form method="post" class="enfant enfant-form">
                  <input type="text" name="prenom_enfant" value="<?= htmlspecialchars($enfant["prenom"]) ?>" required />
                  <input type="text" name="nom_enfant" value="<?= htmlspecialchars($enfant["nom"]) ?>" required />
                  <input type="date" name="date_naissance" value="<?= $enfant["date_naissance"] ?>" required />
                  <button type="submit" name="modifier_enfant" value="<?= $enfant["id"] ?>" class="btn btn-sombre">OK</button>
                  <a href="profil.php" class="btn btn-blanc">Annuler</a>
                </form>
              <?php } else { ?>
                <div class="enfant">
                  <span class="initiale"><?= htmlspecialchars(mb_substr($enfant["prenom"], 0, 1)) ?></span>
                  <div class="enfant-infos">
                    <strong><?= htmlspecialchars($enfant["prenom"] . " " . $enfant["nom"]) ?></strong>
                    <span class="petit">
                      Né(e) le <?= date("d/m/Y", strtotime($enfant["date_naissance"])) ?> · <?= calculerAge($enfant["date_naissance"]) ?> ans
                    </span>
                  </div>
                  <?php if ($enfant["envoyee"] == 1) { ?>
                    <span class="badge badge-vert">Lettre <?= date("Y") ?> envoyée</span>
                  <?php } elseif ($enfant["envoyee"] !== null) { ?>
                    <span class="badge badge-jaune">Brouillon en cours</span>
                  <?php } ?>
                  <a href="profil.php?modifier=<?= $enfant["id"] ?>" class="btn btn-blanc">Modifier</a>
                </div>
              <?php } ?>
            <?php } ?>

            <?php if ($ajouter) { ?>
              <form method="post" class="enfant enfant-form">
                <input type="text" name="prenom_enfant" placeholder="Prénom" required />
                <input type="text" name="nom_enfant" placeholder="Nom" value="<?= htmlspecialchars($parent["nom"]) ?>" required />
                <input type="date" name="date_naissance" required />
                <button type="submit" name="ajouter_enfant" class="btn btn-sombre">Ajouter</button>
                <a href="profil.php" class="btn btn-blanc">Annuler</a>
              </form>
            <?php } ?>
          </div>
        </div>

        <form method="post" class="card profil-droite">
          <h3>Changer de mot de passe</h3>
          <div class="champ">
            <label for="ancien">Mot de passe actuel</label>
            <input type="password" id="ancien" name="ancien" required />
          </div>
          <div class="champ">
            <label for="nouveau">Nouveau mot de passe</label>
            <input type="password" id="nouveau" name="nouveau" required />
          </div>
          <div class="champ">
            <label for="confirmation">Confirmer le nouveau mot de passe</label>
            <input type="password" id="confirmation" name="confirmation" required />
          </div>
          <button type="submit" name="mot_de_passe" class="btn btn-sombre btn-large">Mettre à jour</button>
          <a href="mot-de-passe-oublie.php" class="lien-rouge centre">Mot de passe oublié ? Recevoir un lien par e-mail</a>
        </form>
      </div>
    </main>

<?php include "includes/footer.php"; ?>
