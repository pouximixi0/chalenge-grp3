<?php
require "includes/bdd.php";

$recherche = "";
$categorie = "";
$age = "";
$numPage = 1;
if (isset($_GET["q"])) {
  $recherche = $_GET["q"];
}
if (isset($_GET["categorie"])) {
  $categorie = $_GET["categorie"];
}
if (isset($_GET["age"])) {
  $age = $_GET["age"];
}
if (isset($_GET["page"])) {
  $numPage = $_GET["page"];
}

$filtres = "q=" . urlencode($recherche) . "&categorie=" . urlencode($categorie) . "&age=" . urlencode($age);

$enfant = null;
$dansLettre = [];
$peutAjouter = false;

if (isset($_SESSION["id_parent"])) {
  $enfant = choisirEnfant(listeEnfants($bdd));
}

if ($enfant) {
  $lettre = recupererLettre($bdd, $enfant["id"]);
  $lignes = jouetsLettre($bdd, $lettre["id"]);
  foreach ($lignes as $ligne) {
    $dansLettre[$ligne["id_jouet"]] = $ligne["rang"];
  }
  if ($lettre["envoyee"] == 0 && count($dansLettre) < 5) {
    $peutAjouter = true;
  }
}

if (isset($_POST["id_jouet"]) && $peutAjouter && !isset($dansLettre[$_POST["id_jouet"]])) {
  $req = $bdd->prepare("INSERT INTO lettre_jouet (id_lettre, id_jouet, rang) VALUES (?, ?, ?)");
  $req->execute([$lettre["id"], $_POST["id_jouet"], count($dansLettre) + 1]);
  header("Location: catalogue.php?" . $filtres . "&page=" . $numPage);
  exit;
}

$categories = $bdd->query("SELECT * FROM categorie ORDER BY id")->fetchAll();

$sql = "SELECT jouet.*, categorie.nom AS categorie FROM jouet JOIN categorie ON categorie.id = jouet.id_categorie WHERE jouet.nom LIKE ?";
$params = ["%" . $recherche . "%"];

if ($categorie != "") {
  $sql .= " AND jouet.id_categorie = ?";
  $params[] = $categorie;
}

if ($age != "") {
  $sql .= " AND jouet.tranche_age = ?";
  $params[] = $age;
}

$requete = $bdd->prepare($sql . " ORDER BY jouet.nom");
$requete->execute($params);
$jouets = $requete->fetchAll();

$nbPages = ceil(count($jouets) / 9);
$debut = ($numPage - 1) * 9;
$jouets = array_slice($jouets, $debut, 9);

$ages = [
  "0-2" => "0 – 2 ans",
  "3-5" => "3 – 5 ans",
  "6-8" => "6 – 8 ans",
  "9-12" => "9 – 12 ans",
  "12+" => "12 ans et +",
];

$titre = "Catalogue";
$page = "catalogue";
$css = "catalogue.css";
include "includes/header.php";
?>

    <main class="page">
      <div class="page-top">
        <div>
          <span class="eyebrow eyebrow-rouge">Catalogue de l'atelier</span>
          <h1>Choisissez les jouets de la lettre</h1>
        </div>

        <form class="search" action="catalogue.php" method="get">
          <label for="search-input" class="search-label">Rechercher un jouet</label>
          <div class="search-box">
            <img src="img/assets-noel/icone-loupe.svg" alt="" />
            <input id="search-input" type="search" name="q" value="<?= htmlspecialchars($recherche) ?>" placeholder="Ex. : Jenga" />
          </div>
          <input type="hidden" name="categorie" value="<?= htmlspecialchars($categorie) ?>" />
          <input type="hidden" name="age" value="<?= htmlspecialchars($age) ?>" />
        </form>
      </div>

      <div class="catalogue-layout">
        <form class="filters" action="catalogue.php" method="get">
          <input type="hidden" name="q" value="<?= htmlspecialchars($recherche) ?>" />
          <input type="hidden" name="categorie" value="<?= htmlspecialchars($categorie) ?>" />

          <div class="filter-group">
            <h2 class="filter-title">Catégorie</h2>
            <div class="chips">
              <button type="submit" name="categorie" value="" class="chip <?php if ($categorie == "") echo "active"; ?>">Toutes</button>
              <?php foreach ($categories as $c) { ?>
                <button type="submit" name="categorie" value="<?= $c["id"] ?>" class="chip <?php if ($categorie == $c["id"]) echo "active"; ?>">
                  <?= htmlspecialchars($c["nom"]) ?>
                </button>
              <?php } ?>
            </div>
          </div>

          <div class="filter-group">
            <h2 class="filter-title">Tranche d'âge</h2>
            <label class="radio">
              <input type="radio" name="age" value="" onchange="this.form.submit()" <?php if ($age == "") echo "checked"; ?> />
              Tous les âges
            </label>
            <?php foreach ($ages as $valeur => $texte) { ?>
              <label class="radio">
                <input type="radio" name="age" value="<?= $valeur ?>" onchange="this.form.submit()" <?php if ($age == $valeur) echo "checked"; ?> />
                <?= $texte ?>
              </label>
            <?php } ?>
          </div>

          <?php if ($enfant) { ?>
            <div class="letter-count">
              <strong>Lettre de <?= htmlspecialchars($enfant["prenom"]) ?> :</strong>
              <?= count($dansLettre) ?> jouets sur 5
            </div>
          <?php } ?>
        </form>

        <div class="toys-grid">
          <?php if (count($jouets) == 0) { ?>
            <p>Aucun jouet ne correspond à votre recherche.</p>
          <?php } ?>

          <?php foreach ($jouets as $jouet) { ?>
            <article class="toy-card">
              <?php if (file_exists($jouet["image"])) { ?>
                <img src="<?= htmlspecialchars($jouet["image"]) ?>" alt="<?= htmlspecialchars($jouet["nom"]) ?>" class="toy-image" />
              <?php } else { ?>
                <div class="toy-image toy-photo">Photo du jouet</div>
              <?php } ?>
              <div class="toy-body">
                <div class="toy-tags">
                  <span class="tag tag-category"><?= htmlspecialchars($jouet["categorie"]) ?></span>
                  <span class="tag tag-age"><?= $ages[$jouet["tranche_age"]] ?></span>
                </div>
                <h3 class="toy-name"><?= htmlspecialchars($jouet["nom"]) ?></h3>
                <p class="toy-description"><?= htmlspecialchars($jouet["description"]) ?></p>

                <?php if (isset($dansLettre[$jouet["id"]])) { ?>
                  <button type="button" class="toy-button btn in-letter">✓ Dans la lettre (n° <?= $dansLettre[$jouet["id"]] ?>)</button>
                <?php } elseif ($peutAjouter) { ?>
                  <form method="post">
                    <input type="hidden" name="id_jouet" value="<?= $jouet["id"] ?>" />
                    <button type="submit" class="toy-button btn">Ajouter à la lettre</button>
                  </form>
                <?php } elseif (!isset($_SESSION["id_parent"])) { ?>
                  <a href="connexion.php" class="toy-button btn">Ajouter à la lettre</a>
                <?php } else { ?>
                  <button type="button" class="toy-button btn" disabled>Ajouter à la lettre</button>
                <?php } ?>
              </div>
            </article>
          <?php } ?>
        </div>
      </div>

      <?php if ($nbPages > 1) { ?>
        <div class="pagination">
          <?php for ($i = 1; $i <= $nbPages; $i++) { ?>
            <a href="catalogue.php?<?= $filtres ?>&page=<?= $i ?>" class="<?php if ($i == $numPage) echo "active"; ?>"><?= $i ?></a>
          <?php } ?>
        </div>
      <?php } ?>
    </main>

<?php include "includes/footer.php"; ?>
