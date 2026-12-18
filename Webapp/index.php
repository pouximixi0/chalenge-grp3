<?php
require "includes/bdd.php";

$demandes = $bdd->query("SELECT COUNT(*) FROM lettre_jouet WHERE etat NOT IN ('Lettre reçue', 'Refusé par le Père Noël')")->fetchColumn();
$fabriques = $bdd->query("SELECT COUNT(*) FROM lettre_jouet WHERE etat IN ('Fabriqué', 'Emballé', 'Dans le traîneau', 'Distribué')")->fetchColumn();
$emballes = $bdd->query("SELECT COUNT(*) FROM lettre_jouet WHERE etat IN ('Emballé', 'Dans le traîneau', 'Distribué')")->fetchColumn();

if ($demandes > 0) {
    $pourcentFabriques = round($fabriques * 100 / $demandes);
    $pourcentEmballes = round($emballes * 100 / $demandes);
} else {
    $pourcentFabriques = 0;
    $pourcentEmballes = 0;
}

$titre = "Accueil";
$page = "accueil";
$css = "index.css";
include "includes/header.php";
?>

    <section class="hero">
      <div class="hero-content">
        <div class="hero-text">
          <span class="eyebrow">Atelier du Pôle Nord · Noël 2026</span>
          <h1>Écrivez au Père Noël, suivez vos cadeaux jusqu'au traîneau.</h1>
          <p>
            Une lettre par enfant et par an, jusqu'à 5 jouets du catalogue
            classés par préférence. Les lutins mettent à jour chaque jouet au
            fil de l'atelier.
          </p>
          <div class="hero-buttons">
            <a href="lettre.php" class="btn btn-lettre">Écrire ma lettre</a>
            <a href="catalogue.php" class="btn btn-catalogue">Voir le catalogue</a>
          </div>
        </div>

        <div class="countdown-card">
          <div class="countdown-top">
            <span>Départ du traîneau dans</span>
            <span class="badge-date">24 déc. · 18 h 00</span>
          </div>
          <div class="countdown">
            <div class="case">
              <span class="chiffre rouge" id="jours">0</span>
              <span class="unite">jours</span>
            </div>
            <div class="case">
              <span class="chiffre" id="heures">00</span>
              <span class="unite">heures</span>
            </div>
            <div class="case">
              <span class="chiffre" id="minutes">00</span>
              <span class="unite">minutes</span>
            </div>
            <div class="case">
              <span class="chiffre" id="secondes">00</span>
              <span class="unite">secondes</span>
            </div>
          </div>
          <p>
            Pensez à envoyer votre lettre à temps : les lutins ont besoin de
            quelques jours pour fabriquer et emballer chaque jouet.
          </p>
        </div>
      </div>
      <img src="img/assets-noel/flocon.svg" alt="" class="flocon" style="top: 15px; left: 30%" />
      <img src="img/assets-noel/flocon.svg" alt="" class="flocon" style="top: 150px; left: 45%" />
      <img src="img/assets-noel/flocon.svg" alt="" class="flocon" style="top: 30px; left: 70%" />
      <img src="img/assets-noel/flocon.svg" alt="" class="flocon" style="top: 260px; left: 95%" />
      <img src="img/assets-noel/flocon.svg" alt="" class="flocon" style="top: 380px; left: 2%" />
      <img src="img/assets-noel/sapins-colline.svg" alt="" class="sapins" />
    </section>

    <section class="etapes">
      <div class="container">
        <span class="eyebrow eyebrow-rouge">Comment ça marche</span>
        <h2>Quatre étapes jusqu'au matin de Noël</h2>

        <div class="etapes-liste">
          <div class="etape">
            <span class="etape-numero">1</span>
            <h3>Créez votre compte parent</h3>
            <p>
              Ajoutez un ou plusieurs enfants. Vous seul voyez leurs lettres.
            </p>
          </div>
          <div class="etape">
            <span class="etape-numero">2</span>
            <h3>Choisissez jusqu'à 5 jouets</h3>
            <p>
              Filtrez le catalogue par catégorie et par âge, puis classez-les
              par préférence.
            </p>
          </div>
          <div class="etape">
            <span class="etape-numero">3</span>
            <h3>Envoyez la lettre</h3>
            <p>
              Une lettre par enfant et par an. Une fois envoyée, elle n'est plus
              modifiable.
            </p>
          </div>
          <div class="etape">
            <span class="etape-numero">4</span>
            <h3>Suivez chaque jouet</h3>
            <p>
              De « Lettre reçue » à « Distribué », chaque jouet avance à son
              rythme.
            </p>
          </div>
        </div>
      </div>
    </section>

    <img src="img/assets-noel/vague-neige.svg" alt="" class="vague" />

    <section class="atelier">
      <img src="img/assets-noel/traineau.svg" alt="" class="traineau" />
      <img src="img/assets-noel/lune.svg" alt="" class="lune" />
      <div class="container">
        <span class="eyebrow">Le traîneau en direct</span>
        <h2>Pendant ce temps, à l'atelier...</h2>
        <p class="atelier-texte">
          L'avancement de tous les cadeaux validés par le Père Noël, mis à jour
          par les lutins.
        </p>
        <div class="decollage">
          <img src="img/assets-noel/icone-horloge.svg" alt="" />
          Décollage dans <span id="decollage">0 j · 00:00:00</span>
        </div>

        <div class="stats">
          <div class="stat">
            <div class="stat-top">
              <img src="img/assets-noel/icone-cadeau.svg" alt="" class="stat-icone" />
              <span class="stat-pourcent">100 %</span>
            </div>
            <p>Cadeaux demandés</p>
            <span class="stat-nombre"><?= $demandes ?></span>
            <div class="barre">
              <div class="barre-remplie" style="width: 100%"></div>
            </div>
          </div>

          <div class="stat stat-or">
            <div class="stat-top">
              <img src="img/assets-noel/icone-marteau.svg" alt="" class="stat-icone" />
              <span class="stat-pourcent"><?= $pourcentFabriques ?> %</span>
            </div>
            <p>Fabriqués par les lutins</p>
            <span class="stat-nombre"><?= $fabriques ?></span>
            <div class="barre">
              <div class="barre-remplie" style="width: <?= $pourcentFabriques ?>%"></div>
            </div>
          </div>

          <div class="stat stat-rouge">
            <div class="stat-top">
              <img src="img/assets-noel/icone-noeud.svg" alt="" class="stat-icone" />
              <span class="stat-pourcent"><?= $pourcentEmballes ?> %</span>
            </div>
            <p>Emballés et prêts</p>
            <span class="stat-nombre"><?= $emballes ?></span>
            <div class="barre">
              <div class="barre-remplie" style="width: <?= $pourcentEmballes ?>%"></div>
            </div>
          </div>
        </div>
      </div>
      <img src="img/assets-noel/village.svg" alt="" class="village" />
    </section>

<?php include "includes/footer.php"; ?>
