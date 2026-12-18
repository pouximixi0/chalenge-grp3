let depart = new Date(2026, 11, 24, 18, 0, 0);

function deuxChiffres(n) {
  if (n < 10) {
    return "0" + n;
  }
  return n;
}

function majChrono() {
  let maintenant = new Date();
  let reste = depart.getTime() - maintenant.getTime();

  if (reste < 0) {
    reste = 0;
  }

  let secondes = Math.floor(reste / 1000);
  let jours = Math.floor(secondes / 86400);
  let heures = Math.floor((secondes % 86400) / 3600);
  let minutes = Math.floor((secondes % 3600) / 60);
  secondes = secondes % 60;

  document.getElementById("jours").textContent = jours;
  document.getElementById("heures").textContent = deuxChiffres(heures);
  document.getElementById("minutes").textContent = deuxChiffres(minutes);
  document.getElementById("secondes").textContent = deuxChiffres(secondes);

  let texte = jours + " j · " + deuxChiffres(heures) + ":" + deuxChiffres(minutes) + ":" + deuxChiffres(secondes);
  document.getElementById("decollage").innerHTML = texte;
}

majChrono();
setInterval(majChrono, 1000);
