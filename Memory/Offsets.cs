namespace AssaultCubeCheat.Core
{
    /// <summary>
    /// Centralise les offsets hexadécimaux validés pour AssaultCube v1.3.0.2 (x86).
    /// </summary>
    public static class Offsets
    {
        // Offset de base vers le joueur local depuis ModuleBase (ac_client.exe)
        public const int LocalPlayer = 0x17E0A8;

        // Chaîne de pointeurs vers les munitions de l'arme active
        public const int CurrentWeapon = 0x374;
        public const int WeaponAmmoPtr = 0x14;
        public const int AmmoValue = 0x0;
    }
}