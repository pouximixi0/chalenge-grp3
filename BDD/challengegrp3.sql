SET NAMES utf8mb4;
CREATE DATABASE IF NOT EXISTS sdwdytnqbt_noel CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE sdwdytnqbt_noel;

DROP TABLE IF EXISTS lettre_jouet;
DROP TABLE IF EXISTS lettre;
DROP TABLE IF EXISTS composition;
DROP TABLE IF EXISTS materiau;
DROP TABLE IF EXISTS jouet;
DROP TABLE IF EXISTS categorie;
DROP TABLE IF EXISTS utilisateur;
DROP TABLE IF EXISTS atelier;
DROP TABLE IF EXISTS enfant;
DROP TABLE IF EXISTS parent;

CREATE TABLE parent (
  id INT AUTO_INCREMENT PRIMARY KEY,
  prenom VARCHAR(50) NOT NULL,
  nom VARCHAR(50) NOT NULL,
  email VARCHAR(100) NOT NULL UNIQUE,
  mot_de_passe VARCHAR(255) NOT NULL,
  token VARCHAR(32) NULL
);

CREATE TABLE enfant (
  id INT AUTO_INCREMENT PRIMARY KEY,
  id_parent INT NOT NULL,
  prenom VARCHAR(50) NOT NULL,
  nom VARCHAR(50) NOT NULL,
  date_naissance DATE NOT NULL,
  sage TINYINT(1) NOT NULL DEFAULT 1,
  FOREIGN KEY (id_parent) REFERENCES parent(id) ON DELETE CASCADE
);

CREATE TABLE atelier (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nom VARCHAR(50) NOT NULL
);

CREATE TABLE utilisateur (
  id INT AUTO_INCREMENT PRIMARY KEY,
  login VARCHAR(50) NOT NULL UNIQUE,
  nom VARCHAR(50) NOT NULL,
  mot_de_passe VARCHAR(64) NOT NULL,
  role VARCHAR(20) NOT NULL,
  id_atelier INT NULL,
  FOREIGN KEY (id_atelier) REFERENCES atelier(id)
);

CREATE TABLE categorie (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nom VARCHAR(50) NOT NULL,
  id_atelier INT NOT NULL,
  FOREIGN KEY (id_atelier) REFERENCES atelier(id)
);

CREATE TABLE jouet (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nom VARCHAR(100) NOT NULL,
  description VARCHAR(255) NOT NULL,
  image VARCHAR(255) NULL,
  id_categorie INT NOT NULL,
  tranche_age VARCHAR(10) NOT NULL,
  FOREIGN KEY (id_categorie) REFERENCES categorie(id)
);

CREATE TABLE materiau (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nom VARCHAR(50) NOT NULL,
  unite VARCHAR(20) NOT NULL,
  stock INT NOT NULL DEFAULT 0,
  seuil_min INT NOT NULL DEFAULT 10
);

CREATE TABLE composition (
  id_jouet INT NOT NULL,
  id_materiau INT NOT NULL,
  quantite INT NOT NULL,
  PRIMARY KEY (id_jouet, id_materiau),
  FOREIGN KEY (id_jouet) REFERENCES jouet(id) ON DELETE CASCADE,
  FOREIGN KEY (id_materiau) REFERENCES materiau(id)
);

CREATE TABLE lettre (
  id INT AUTO_INCREMENT PRIMARY KEY,
  id_enfant INT NOT NULL,
  annee INT NOT NULL,
  message TEXT NOT NULL,
  envoyee TINYINT(1) NOT NULL DEFAULT 0,
  date_envoi DATETIME NULL,
  UNIQUE (id_enfant, annee),
  FOREIGN KEY (id_enfant) REFERENCES enfant(id) ON DELETE CASCADE
);

CREATE TABLE lettre_jouet (
  id INT AUTO_INCREMENT PRIMARY KEY,
  id_lettre INT NOT NULL,
  id_jouet INT NOT NULL,
  rang INT NOT NULL,
  etat VARCHAR(30) NOT NULL DEFAULT 'Lettre reçue',
  id_lutin INT NULL,
  FOREIGN KEY (id_lettre) REFERENCES lettre(id) ON DELETE CASCADE,
  FOREIGN KEY (id_jouet) REFERENCES jouet(id),
  FOREIGN KEY (id_lutin) REFERENCES utilisateur(id) ON DELETE SET NULL
);

INSERT INTO atelier (id, nom) VALUES
(1, 'Atelier du bois'),
(2, 'Atelier de couture'),
(3, 'Atelier mécanique'),
(4, 'Atelier création');

INSERT INTO utilisateur (id, login, nom, mot_de_passe, role, id_atelier) VALUES
(1, 'pere.noel', 'Père Noël', SHA2('noel', 256), 'pere_noel', NULL),
(2, 'chef', 'Chef d''atelier', SHA2('chef', 256), 'chef', NULL),
(3, 'pin', 'Lutin Pin', SHA2('lutin', 256), 'lutin', 1),
(4, 'flocon', 'Lutin Flocon', SHA2('lutin', 256), 'lutin', 2),
(5, 'grelot', 'Lutin Grelot', SHA2('lutin', 256), 'lutin', 3),
(6, 'givre', 'Lutin Givre', SHA2('lutin', 256), 'lutin', 4),
(7, 'sucre', 'Lutin Sucre d''orge', SHA2('lutin', 256), 'lutin', 1);

INSERT INTO categorie (id, nom, id_atelier) VALUES
(1, 'Poupées', 2),
(2, 'Sciences et chimie', 4),
(3, 'Plein air', 3),
(4, 'Loisirs créatifs', 4),
(5, 'Jeux d''adresse', 1),
(6, 'Jeux de société', 1),
(7, 'Figurines et véhicules', 3),
(8, 'Bébé', 2);

INSERT INTO jouet (nom, description, image, id_categorie, tranche_age) VALUES
('Aqua Dots', 'Perles colorées qui se collent avec un peu d''eau. Retirées en 2007 : leur colle devenait toxique une fois avalée.', 'img/jouets/aqua-dots.jpg', 4, '6-8'),
('Lawn Darts', 'Grandes fléchettes de jardin à lancer vers une cible au sol. Interdites aux États-Unis en 1988 : leur lourde pointe en métal a causé de graves blessures à la tête.', 'img/jouets/lawn-darts.jpg', 3, '9-12'),
('My Friend Cayla', 'Poupée connectée qui discute avec l''enfant. Interdite en Allemagne en 2017 car elle pouvait servir à espionner.', 'img/jouets/my-friend-cayla.jpg', 1, '6-8'),
('Cabbage Patch Snacktime Kids', 'Poupée qui « mange » de faux aliments. Retirée en 1997 : elle avalait aussi les cheveux et les doigts.', 'img/jouets/snacktime-kids.jpg', 1, '3-5'),
('Gilbert U-238 Atomic Energy Lab', 'Laboratoire de physique de 1950 avec de vrais échantillons radioactifs et un compteur Geiger. Danger : les enfants manipulaient de l''uranium et s''exposaient à la radioactivité.', 'img/jouets/gilbert-u238.jpg', 2, '12+'),
('Tho-Radia', 'Crème de beauté des années 1930 qui contenait du radium et du thorium. Danger : ces éléments radioactifs appliqués sur la peau peuvent provoquer des cancers.', 'img/jouets/tho-radia.jpg', 2, '12+'),
('Radior', 'Gamme de cosmétiques au radium vendue dans les années 1920. Danger : le radium est radioactif et exposait la peau à des rayonnements nocifs.', 'img/jouets/radior.jpg', 2, '12+'),
('Doramad', 'Dentifrice radioactif allemand des années 1940, au thorium. Danger : on se brossait les dents chaque jour avec une substance radioactive.', 'img/jouets/doramad.jpg', 2, '12+'),
('Austin Magic Pistol', 'Pistolet des années 1950 qui tirait des balles de ping-pong grâce à une petite explosion de gaz. Danger : le gaz produit était inflammable, avec un risque de brûlures.', 'img/jouets/austin-magic-pistol.jpg', 7, '9-12'),
('Water Wiggle', 'Tuyau d''arrosage en forme de serpent qui s''agite dans le jardin. Retiré dans les années 1970 : des enfants se sont étouffés en le mettant dans leur bouche.', 'img/jouets/water-wiggle.jpg', 3, '3-5'),
('Barbie Roller Skating', 'Barbie en patins à roulettes. Retirée parce que ses accessoires pouvaient se coincer dans les cheveux.', 'img/jouets/barbie-roller-skating.jpg', 1, '3-5'),
('Manège chapeau de sorcière', 'Grand manège de jardin en forme de chapeau pointu qui tourne et se balance. Danger : les enfants pouvaient tomber ou se coincer contre le poteau central.', 'img/jouets/chapeau-de-sorciere.jpg', 3, '6-8'),
('Battlestar Galactica Colonial Viper', 'Vaisseau de la série avec missiles à ressort. Rappelé en 1978 après qu''un enfant en a avalé un.', 'img/jouets/colonial-viper.jpg', 7, '6-8'),
('Poupées en celluloïd', 'Poupées anciennes en celluloïd, une matière très inflammable. Danger : elles pouvaient prendre feu près d''une flamme ou d''une source de chaleur.', 'img/jouets/poupee-celluloid.jpg', 1, '3-5'),
('Soldats de plomb', 'Figurines de soldats peintes à la main, en plomb. Danger : le plomb est toxique, surtout quand l''enfant met les figurines à la bouche.', 'img/jouets/soldats-de-plomb.jpg', 7, '6-8'),
('Thingmaker', 'Moules à chauffer pour fabriquer des insectes en gélatine. La plaque devenait brûlante.', 'img/jouets/thingmaker.jpg', 4, '9-12'),
('Super Elastic Bubble Plastic', 'Tube de pâte pour souffler des bulles en plastique. Le solvant était toxique à respirer.', 'img/jouets/super-elastic-bubble.jpg', 4, '6-8'),
('Gilbert Glass Blowing Set', 'Coffret des années 1950 pour apprendre à souffler le verre avec un chalumeau. Danger : flamme et verre brûlant, avec des risques de brûlures et de coupures.', 'img/jouets/gilbert-glass-blowing.jpg', 2, '12+'),
('Fausse neige à l''amiante', 'Fausse neige pour décorer le sapin, faite en amiante jusqu''aux années 1950. Danger : les fibres d''amiante respirées provoquent de graves maladies des poumons.', 'img/jouets/fausse-neige-amiante.jpg', 4, '6-8'),
('Kix Atomic Bomb Ring', 'Bague cadeau des céréales Kix (1947) où l''on voyait des étincelles radioactives. Danger : elle contenait un peu de polonium, un élément radioactif.', 'img/jouets/kix-atomic-ring.jpg', 7, '6-8'),
('Serpents de pharaon', 'Pastilles qui se transforment en long serpent de cendre quand on les allume. Danger : la version d''origine au mercure dégageait des fumées très toxiques.', 'img/jouets/serpents-de-pharaon.jpg', 2, '12+'),
('Labyrinthes au mercure', 'Petit labyrinthe où l''on guide une goutte de mercure jusqu''à la sortie. Danger : le mercure est toxique et ses vapeurs s''échappent si le jouet se casse.', 'img/jouets/labyrinthe-mercure.jpg', 5, '6-8'),
('CSI Fingerprint Examination Kit', 'Kit d''enquêteur pour relever des empreintes. Rappelé en 2009 : la poudre contenait de l''amiante.', 'img/jouets/csi-fingerprint-kit.jpg', 2, '9-12'),
('Boules yo-yo à eau', 'Balle remplie d''eau au bout d''un fil élastique. Interdite dans plusieurs pays en 2003 : le fil pouvait s''enrouler autour du cou de l''enfant.', 'img/jouets/yoyo-water-ball.jpg', 5, '3-5'),
('Fisher-Price Rock ''n Play Sleeper', 'Transat à bascule pour bébé, rappelé en 2019 : des bébés se sont retournés dedans et sont morts étouffés.', 'img/jouets/rock-n-play.jpg', 8, '0-2'),
('Jenga', 'Tour de 54 blocs en bois : on retire un bloc à tour de rôle sans faire tomber la tour. Aucun danger particulier.', 'img/jouets/jenga.jpg', 6, '6-8'),
('Télécran', 'Écran magique : deux boutons pour dessiner, on secoue pour tout effacer. Sans danger, sauf si l''écran casse : la poudre d''aluminium à l''intérieur ne doit pas être respirée.', 'img/jouets/telecran.jpg', 4, '3-5'),
('Billes', 'Sac de 50 billes en verre de toutes les couleurs. Danger : petites pièces qui peuvent étouffer les enfants de moins de 3 ans.', 'img/jouets/billes.jpg', 5, '6-8'),
('Lite-Brite', 'Tableau lumineux où l''on plante des petites fiches de couleur pour faire des dessins. Danger : les petites fiches peuvent être avalées par les plus jeunes.', 'img/jouets/lite-brite.jpg', 4, '3-5'),
('Toupie', 'Toupie en bois peinte qui tourne longtemps. Aucun danger particulier.', 'img/jouets/toupie.jpg', 5, '3-5');

INSERT INTO materiau (id, nom, unite, stock, seuil_min) VALUES
(1, 'Bois', 'planche', 120, 30),
(2, 'Peinture', 'pot', 40, 15),
(3, 'Ruban', 'rouleau', 60, 20),
(4, 'Tissu', 'mètre', 25, 20),
(5, 'Laine', 'pelote', 8, 10),
(6, 'Plastique', 'kg', 50, 20),
(7, 'Métal', 'pièce', 12, 15),
(8, 'Carton', 'feuille', 80, 20),
(9, 'Piles', 'pile', 30, 20);

INSERT INTO composition (id_jouet, id_materiau, quantite) VALUES
(1, 6, 1), (1, 8, 1), (1, 3, 1),
(2, 7, 2), (2, 6, 1), (2, 8, 1), (2, 3, 1),
(3, 6, 1), (3, 4, 1), (3, 9, 3), (3, 3, 1),
(4, 6, 1), (4, 4, 1), (4, 9, 2), (4, 3, 1),
(5, 7, 2), (5, 8, 2), (5, 9, 2), (5, 3, 1),
(6, 6, 1), (6, 8, 1), (6, 3, 1),
(7, 6, 1), (7, 8, 1), (7, 3, 1),
(8, 7, 1), (8, 8, 1), (8, 3, 1),
(9, 7, 2), (9, 6, 1), (9, 3, 1),
(10, 6, 2), (10, 3, 1),
(11, 6, 1), (11, 4, 1), (11, 3, 1),
(12, 7, 4), (12, 2, 1), (12, 3, 1),
(13, 6, 2), (13, 2, 1), (13, 3, 1),
(14, 6, 1), (14, 4, 1), (14, 2, 1), (14, 3, 1),
(15, 7, 2), (15, 2, 1), (15, 3, 1),
(16, 7, 2), (16, 6, 1), (16, 9, 2), (16, 3, 1),
(17, 6, 1), (17, 8, 1), (17, 3, 1),
(18, 7, 2), (18, 8, 2), (18, 3, 1),
(19, 8, 1), (19, 3, 1),
(20, 7, 1), (20, 8, 1), (20, 3, 1),
(21, 8, 1), (21, 3, 1),
(22, 6, 1), (22, 7, 1), (22, 3, 1),
(23, 6, 1), (23, 8, 1), (23, 3, 1),
(24, 6, 1), (24, 3, 1),
(25, 6, 2), (25, 4, 2), (25, 7, 1), (25, 3, 1),
(26, 1, 3), (26, 3, 1),
(27, 6, 2), (27, 2, 1), (27, 3, 1),
(28, 4, 1), (28, 3, 1),
(29, 6, 2), (29, 9, 2), (29, 3, 1),
(30, 1, 1), (30, 2, 1), (30, 3, 1);