<?php
session_start();

$bdd = new PDO("mysql:host=localhost;dbname=sdwdytnqbt_noel;charset=utf8mb4", "root", "");

function verifierConnexion()
{
  if (!isset($_SESSION["id_parent"])) {
    header("Location: connexion.php");
    exit;
  }
}

function listeEnfants($bdd)
{
  $requete = $bdd->prepare("SELECT * FROM enfant WHERE id_parent = ? ORDER BY date_naissance");
  $requete->execute([$_SESSION["id_parent"]]);
  return $requete->fetchAll();
}

function choisirEnfant($enfants)
{
  if (count($enfants) == 0) {
    return null;
  }

  if (isset($_GET["enfant"])) {
    $_SESSION["enfant"] = $_GET["enfant"];
  }

  if (isset($_SESSION["enfant"])) {
    foreach ($enfants as $e) {
      if ($e["id"] == $_SESSION["enfant"]) {
        return $e;
      }
    }
  }

  $_SESSION["enfant"] = $enfants[0]["id"];
  return $enfants[0];
}

function recupererLettre($bdd, $idEnfant)
{
  $requete = $bdd->prepare("SELECT * FROM lettre WHERE id_enfant = ? AND annee = ?");
  $requete->execute([$idEnfant, date("Y")]);
  $lettre = $requete->fetch();

  if ($lettre == false) {
    $req = $bdd->prepare("INSERT INTO lettre (id_enfant, annee, message) VALUES (?, ?, '')");
    $req->execute([$idEnfant, date("Y")]);

    $requete->execute([$idEnfant, date("Y")]);
    $lettre = $requete->fetch();
  }

  return $lettre;
}

function jouetsLettre($bdd, $idLettre)
{
  $requete = $bdd->prepare("SELECT lettre_jouet.*, jouet.nom FROM lettre_jouet JOIN jouet ON jouet.id = lettre_jouet.id_jouet WHERE id_lettre = ? ORDER BY rang");
  $requete->execute([$idLettre]);
  return $requete->fetchAll();
}

function calculerAge($dateNaissance)
{
  $naissance = new DateTime($dateNaissance);
  $aujourdhui = new DateTime();
  $difference = $naissance->diff($aujourdhui);
  return $difference->y;
}
