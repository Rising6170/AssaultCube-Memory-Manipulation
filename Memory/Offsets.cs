namespace AssaultCubeCheat.Memory
{
    /// <summary>
    /// offsets hexadécimaux pour AssaultCube v1.3.0.2
    /// </summary>
    public static class Offsets
    {
        // Offset de base vers le joueur local depuis ModuleBase (ac_client.exe)
        public const int LocalPlayer = 0x17E0A8;

        // Chaîne de pointeurs vers les munitions de l'arme active
        public const int CurrentWeapon = 0x374;
        public const int WeaponAmmoPtr = 0x14;
        public const int AmmoValue = 0x0;

        // Pointeur vers la liste des joueurs depuis ModuleBase
        public const int EntityList = 0x18AC04;

        // Nombre actuel de joueurs dans la partie depuis ModuleBase
        public const int EntityCount = 0x18AC0C;

        // Matrice de vue 4x4 (16 floats = 64 octets) depuis ModuleBase
        public const int ViewMatrix = 0x17DFD0;

        // Offsets relatifs à chaque objet PlayerEntity
        public const int HeadPos = 0x4;   // X = +0x4, Y = +0x8, Z = +0xC
        public const int FeetPos = 0x28;  // X = +0x28, Y = +0x2C, Z = +0x30
        public const int Yaw = 0x34;      // Angle horizontal de la caméra (float)
        public const int Pitch = 0x38;    // Angle vertical de la caméra (float)
        public const int Health = 0xEC;   // Points de vie (int)
        public const int Team = 0x30C;    // Équipe du joueur (int : 0 ou 1)
    }
}