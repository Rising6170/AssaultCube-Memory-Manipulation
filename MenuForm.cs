using AssaultCubeCheat.Core;

namespace AssaultCubeCheat
{
    public partial class MenuForm : Form
    {
        private const string TargetProcessName = "ac_client";
        private const int InfiniteAmmoValue = 999;

        private readonly Memory _memory = new();

        public MenuForm()
        {
            InitializeComponent();

            // Configuration de la boucle principale (50 ms)
            timerMain.Interval = 50;
            timerMain.Tick += TimerMain_Tick;
            timerMain.Start();
        }

        private void TimerMain_Tick(object? sender, EventArgs e)
        {
            if (!chkInfiniteAmmo.Checked)
                return;

            // Attachement
            if (!_memory.IsAttached() && !_memory.Attach(TargetProcessName))
                return;

            ApplyInfiniteAmmo();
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

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timerMain.Stop();
            _memory.Dispose();
            base.OnFormClosing(e);
        }
    }
}