# AssaultCube-Memory-Manipulation

Ce projet est une application Windows développée en C# (.NET 10 / Windows Forms, architecture x86) dédiée à l'interaction directe avec la mémoire d'un processus externe sous Windows via l'API Win32. Ce projet met en pratique la lecture et l'écriture mémoire en temps réel, la résolution de chaînes de pointeurs multiniveaux, la projection géométrique 3D vers 2D ainsi que le rendu graphique en superposition sur le jeu 32 bits **AssaultCube v1.3.0.2** (`ac_client.exe`).

L'architecture est structurée de manière modulaire afin de séparer nettement la couche d'accès bas niveau à la mémoire (`Memory`), les utilitaires mathématiques et système (`Tools`) et l'interface utilisateur (`UI`).

---

## Fonctionnalités

### Munitions infinies
- Attachement sécurisé au processus `ac_client` via `OpenProcess` avec les droits minimaux requis (`PROCESS_VM_OPERATION`, `PROCESS_VM_READ`, `PROCESS_VM_WRITE`).
- Résolution étape par étape de la chaîne de pointeurs depuis `ModuleBase` :
  `ModuleBase + 0x17E0A8 -> +0x374 -> +0x14 -> +0x0`.
- Vérification de chaque pointeur (`IntPtr.Zero`) avant déréférencement et écriture périodique de la valeur des munitions (`timerMain` à 1000 ms).

### Wallhack (ESP 2D)
- Lecture en bloc de la `ViewMatrix` (4x4 OpenGL, 16 `float` / 64 octets) et parcours de `EntityList` jusqu'à `EntityCount`.
- Filtrage des entités invalides, mortes (`Health <= 0`) ou alliées (`Team == localTeam`).
- Projection des coordonnées 3D (tête et pieds) vers l'écran 2D via `Projection3D.WorldToScreen`.
- Superposition d'une fenêtre WinForms transparente, sans bordure, `TopMost`, à double tampon (`DoubleBuffered = true`) et *click-through* (`WS_EX_LAYERED | WS_EX_TRANSPARENT`), synchronisée sur le rectangle de la fenêtre du jeu (`GetWindowRect`) toutes les 16 ms.

### Aimbot
- Recherche de l'ennemi vivant le plus proche en distance euclidienne 3D.
- Calcul des angles `Yaw` et `Pitch` vers la tête de la cible via `Math.Atan2` selon le repère d'AssaultCube.
- Activation conditionnelle uniquement lorsque la case est cochée **et** que le bouton droit de la souris (`VK_RBUTTON = 0x02`) est maintenu (`GetAsyncKeyState`).

*(Note : certains contrôles visuels supplémentaires présents dans `MenuForm.Designer.cs` — God Mode, barre de menus, réglage de fréquence et menu déroulant de priorité — sont uniquement des maquettes d'interface sans logique associée.)*

---

## Architecture du projet

```text
AssaultCube-Memory-Manipulation/
├── AssaultCubeCheat.csproj     # Configuration du projet (.NET 10 Windows, AnyCPU/x86)
├── AssaultCubeCheat.slnx       # Fichier solution Visual Studio
├── Program.cs                  # Point d'entrée de l'application WinForms
├── Memory/
│   ├── Memory.cs               # Encapsulation Win32 (OpenProcess, Read/WriteProcessMemory, CloseHandle)
│   ├── Offsets.cs              # Centralisation des offsets hexadécimaux (v1.3.0.2)
│   └── PlayerEntity.cs         # Modèle de données d'un joueur (vie, équipe, tête, pieds)
├── Tools/
│   ├── Aimbot.cs               # Sélection de cible 3D et calcul des angles Yaw/Pitch
│   ├── GameWatcher.cs          # Détection du processus ac_client et récupération de GetWindowRect
│   └── Projection3D.cs         # Conversion WorldToScreen (ViewMatrix OpenGL -> coordonnées 2D)
└── UI/
    ├── CheatState.cs           # État global des fonctionnalités actives
    ├── MenuForm.cs             # Fenêtre de contrôle et boucles Timers
    ├── MenuForm.Designer.cs    # Définition des composants graphiques WinForms
    └── OverlayForm.cs          # Fenêtre transparente click-through pour le rendu ESP 2D
```

---

## Utilisation

1. Lancer **AssaultCube v1.3.0.2** (`ac_client.exe`), de préférence en mode fenêtré pour l'affichage de l'overlay.
2. Lancer `AssaultCubeCheat`.
3. Activer les options souhaitées depuis l'interface :
   - **Munitions infinies**
   - **Wallhack (ESP 2D)**
   - **Aimbot (Clic droit)** : maintenir le clic droit en jeu pour orienter la visée vers l'ennemi le plus proche.

---

## Licence

Ce projet est distribué sous licence **GNU General Public License v3.0**. Voir le fichier [LICENSE](LICENSE) pour plus de détails.