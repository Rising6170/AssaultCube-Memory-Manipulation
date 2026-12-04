using System.Collections.Generic;
using System.Drawing;
using AssaultCubeCheat.Tools;
using AssaultCubeCheat.Memory;

namespace AssaultCubeCheat.UI
{
    public partial class MenuForm : Form
    {
        private const string TargetProcessName = "ac_client";
        private const int InfiniteAmmoValue = 9999; //on peut choisir n'importe quel nombre tant qu'il est inférieur à 2147483647 (la limite d'un int, 32 bits)
        private const int MaxPlayers = 32; // sécurité

        private readonly Memory.Memory _memory = new();
        private readonly GameWatcher _gameWatcher = new();
        private readonly OverlayForm _overlayForm = new();
        private readonly Aimbot _aimbot = new();

        public MenuForm()
        {
            InitializeComponent();

            // Configuration de la boucle des munitions (1000 ms)
            //la valeur 9999 sera écrite toutes les secondes dans la mémoire, on peut choisir un délai plus court mais on ne pourra jamais vider un chargeur de 9999 en 1 seconde, donc on préserve des ressources CPU
            timerMain.Interval = 1000;
            timerMain.Tick += TimerMain_Tick;
            timerMain.Start();

            // Configuration de la boucle de l'overlay ESP (16 ms = 60 FPS)
            //la position des ennemis sera affichée 60 fois par seconde, ce qui correspond à la fréquence de rafraichissement standard de 60hz des écrans
            timerOverlay.Interval = 16;
            timerOverlay.Tick += TimerOverlay_Tick;
            timerOverlay.Start();
        }

        private void TimerMain_Tick(object? sender, EventArgs e)
        {
            if (CheatState.InfiniteAmmo == false)
                return;

            // Attachement au processus du jeu s'il tourne
            if (!_memory.IsAttached() && !_memory.Attach(TargetProcessName))
                return;

            ApplyInfiniteAmmo();
        }

        private void TimerOverlay_Tick(object? sender, EventArgs e)
        {
            if (CheatState.Wallhack == false && CheatState.Aimbot == false)
            {
                HideOverlay();
                return;
            }

            // Attachement au processus du jeu s'il tourne
            if (!_memory.IsAttached() && !_memory.Attach(TargetProcessName))
            {
                HideOverlay();
                return;
            }

            // Exécute l'Aimbot si activé (et si le clic droit est maintenu)
            if (CheatState.Aimbot == true)
            {
                _aimbot.Update(_memory);
            }

            if (CheatState.Wallhack == false)
            {
                HideOverlay();
                return;
            }

            // Vérifie si le jeu est lancé et récupère la taille/position de sa fenêtre
            Rectangle gameRect;
            if (_gameWatcher.TryGetGameWindowRect(out gameRect) == false)
            {
                HideOverlay();
                return;
            }

            List<Rectangle> enemyBoxes = ReadEnemyBoxes(gameRect.Width, gameRect.Height);

            if (_overlayForm.Visible == false)
            {
                _overlayForm.Show();
            }

            _overlayForm.UpdateOverlay(gameRect, enemyBoxes);
        }

        private void HideOverlay()
        {
            _overlayForm.ClearBoxes();

            if (_overlayForm.Visible == true)
            {
                _overlayForm.Hide();
            }
        }

        private void ApplyInfiniteAmmo()
        {
            IntPtr moduleBase = _memory.GetModuleBase();
            if (moduleBase == IntPtr.Zero)
                return;

            // Résolution sécurisée de la chaîne de pointeurs (vérification à chaque étape)
            IntPtr localPlayer = _memory.ReadPointer(IntPtr.Add(moduleBase, Offsets.LocalPlayer));
            if (localPlayer == IntPtr.Zero)
                return;

            IntPtr currentWeapon = _memory.ReadPointer(IntPtr.Add(localPlayer, Offsets.CurrentWeapon));
            if (currentWeapon == IntPtr.Zero)
                return;

            IntPtr weaponAmmoPtr = _memory.ReadPointer(IntPtr.Add(currentWeapon, Offsets.WeaponAmmoPtr));
            if (weaponAmmoPtr == IntPtr.Zero)
                return;

            IntPtr ammoAddress = IntPtr.Add(weaponAmmoPtr, Offsets.AmmoValue);
            if (ammoAddress == IntPtr.Zero)
                return;

            _memory.WriteInt(ammoAddress, InfiniteAmmoValue);
        }

        private List<Rectangle> ReadEnemyBoxes(int screenWidth, int screenHeight)
        {
            List<Rectangle> boxes = new();

            IntPtr moduleBase = _memory.GetModuleBase();
            if (moduleBase == IntPtr.Zero)
                return boxes;

            IntPtr localPlayer = _memory.ReadPointer(IntPtr.Add(moduleBase, Offsets.LocalPlayer));
            if (localPlayer == IntPtr.Zero)
                return boxes;

            int localTeam = _memory.ReadInt(IntPtr.Add(localPlayer, Offsets.Team));

            int entityCount = _memory.ReadInt(IntPtr.Add(moduleBase, Offsets.EntityCount));
            if (entityCount <= 1 || entityCount > MaxPlayers)
                return boxes;

            IntPtr entityList = _memory.ReadPointer(IntPtr.Add(moduleBase, Offsets.EntityList));
            if (entityList == IntPtr.Zero)
                return boxes;

            // Lecture des 16 floats (64 octets) de la matrice de vue
            byte[]? matrixBytes = _memory.ReadBytes(IntPtr.Add(moduleBase, Offsets.ViewMatrix), 64);
            if (matrixBytes == null || matrixBytes.Length < 64)
                return boxes;

            float[] viewMatrix = new float[16];
            for (int i = 0; i < 16; i++)
            {
                viewMatrix[i] = BitConverter.ToSingle(matrixBytes, i * 4);
            }

            // Parcours de la liste des joueurs (en 32 bits, chaque pointeur fait 4 octets)
            for (int i = 0; i < entityCount; i++)
            {
                IntPtr entityPtr = _memory.ReadPointer(IntPtr.Add(entityList, i * 4));
                if (entityPtr == IntPtr.Zero || entityPtr == localPlayer)
                    continue;

                PlayerEntity player = ReadPlayerEntity(entityPtr);

                // Ignore les joueurs morts ou invalides
                if (player.Health <= 0 || player.Health > 1000)
                    continue;

                // Ignore les alliés (même équipe que nous)
                if (player.Team == localTeam)
                    continue;

                Point head2D;
                Point feet2D;

                bool headVisible = Projection3D.WorldToScreen(
                    viewMatrix, player.HeadX, player.HeadY, player.HeadZ,
                    screenWidth, screenHeight, out head2D);

                bool feetVisible = Projection3D.WorldToScreen(
                    viewMatrix, player.FeetX, player.FeetY, player.FeetZ,
                    screenWidth, screenHeight, out feet2D);

                if (headVisible && feetVisible)
                {
                    int boxHeight = Math.Abs(feet2D.Y - head2D.Y);
                    if (boxHeight > 2)
                    {
                        int boxWidth = boxHeight / 2;
                        int boxX = head2D.X - (boxWidth / 2);
                        int boxY = Math.Min(head2D.Y, feet2D.Y);

                        boxes.Add(new Rectangle(boxX, boxY, boxWidth, boxHeight));
                    }
                }
            }

            return boxes;
        }

        private PlayerEntity ReadPlayerEntity(IntPtr entityPtr)
        {
            PlayerEntity player = new();

            player.Health = _memory.ReadInt(IntPtr.Add(entityPtr, Offsets.Health));
            player.Team = _memory.ReadInt(IntPtr.Add(entityPtr, Offsets.Team));

            player.HeadX = _memory.ReadFloat(IntPtr.Add(entityPtr, Offsets.HeadPos));
            player.HeadY = _memory.ReadFloat(IntPtr.Add(entityPtr, Offsets.HeadPos + 4));
            player.HeadZ = _memory.ReadFloat(IntPtr.Add(entityPtr, Offsets.HeadPos + 8));

            player.FeetX = _memory.ReadFloat(IntPtr.Add(entityPtr, Offsets.FeetPos));
            player.FeetY = _memory.ReadFloat(IntPtr.Add(entityPtr, Offsets.FeetPos + 4));
            player.FeetZ = _memory.ReadFloat(IntPtr.Add(entityPtr, Offsets.FeetPos + 8));

            return player;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timerMain.Stop();
            timerOverlay.Stop();
            _overlayForm.Close();
            _overlayForm.Dispose();
            _memory.Dispose();
            base.OnFormClosing(e);
        }

        private void chkInfiniteAmmo_CheckedChanged(object sender, EventArgs e)
        {
            CheatState.InfiniteAmmo = chkInfiniteAmmo.Checked;
        }

        private void chkWallhack_CheckedChanged(object sender, EventArgs e)
        {
            CheatState.Wallhack = chkWallhack.Checked;

            if (CheatState.Wallhack == false)
            {
                HideOverlay();
            }
        }

        private void chkAimbot_CheckedChanged(object sender, EventArgs e)
        {
            CheatState.Aimbot = chkAimbot.Checked;
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
        }
    }
}