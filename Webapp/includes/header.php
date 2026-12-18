<!doctype html>
<html lang="fr">
  <head>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>La lettre - <?= $titre ?></title>
    <link rel="icon" href="img/favicon.ico" />

    <link href="https://fonts.googleapis.com/css2?family=Fraunces:wght@500;700&display=swap" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Caveat:wght@500;700&display=swap" rel="stylesheet" />

    <link href="css/main.css" rel="stylesheet" />
    <link href="css/header.css" rel="stylesheet" />
    <link href="css/component.css" rel="stylesheet" />
    <link href="css/<?= $css ?>" rel="stylesheet" />
  </head>
  <body>
    <!-- MENU -->
    <header class="header">
      <div class="header-content">
        <a href="index.php" class="logo">
          <img src="img/logo.png" alt="logo" />
          <span>La boîte aux lettres du Père Noël</span>
        </a>

        <?php if ($page == "connexion") { ?>
          <a href="index.php" class="retour">← Retour à l'accueil</a>
        <?php } else { ?>
          <nav class="nav">
            <a href="index.php" <?php if ($page == "accueil") echo 'class="active"'; ?>>Accueil</a>
            <a href="catalogue.php" <?php if ($page == "catalogue") echo 'class="active"'; ?>>Catalogue</a>
            <a href="lettre.php" <?php if ($page == "lettre") echo 'class="active"'; ?>>Ma lettre</a>
            <a href="suivi.php" <?php if ($page == "suivi") echo 'class="active"'; ?>>Suivi</a>
            <a href="profil.php" <?php if ($page == "profil") echo 'class="active"'; ?>>Mon compte</a>
            <?php if (isset($_SESSION["id_parent"])) { ?>
              <a href="deconnexion.php" class="nav-button btn">Se déconnecter</a>
            <?php } else { ?>
              <a href="connexion.php" class="nav-button btn">Connexion</a>
            <?php } ?>
          </nav>
        <?php } ?>
      </div>
    </header>

    <?php if ($page == "accueil" || $page == "connexion") { ?>
      <img src="img/assets-noel/guirlande.svg" alt="" class="guirlande" />
    <?php } else { ?>
      <img src="img/assets-noel/bande-noel.svg" alt="" class="bande-noel" />
    <?php } ?>
