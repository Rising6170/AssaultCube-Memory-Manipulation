using System.Runtime.InteropServices;
using AssaultCubeCheat.Memory;
using AssaultCubeCheat.UI;

namespace AssaultCubeCheat.Tools
{
    public class Aimbot
    {
        private const int VkRButton = 0x02; // Code de la touche Clic droit
        private const int MaxPlayers = 32;

        // Vérifie si la touche Clic droit est maintenue enfoncée
        public bool IsAimKeyPressed()
        {
            short keyState = GetAsyncKeyState(VkRButton);
            return (keyState & 0x8000) != 0;
        }

        // Recherche l'ennemi vivant le plus proche et oriente la caméra vers sa tête
        public void Update(Memory.Memory memory)
        {
            if (CheatState.Aimbot == false || IsAimKeyPressed() == false)
            {
                return;
            }

            if (memory == null || memory.IsAttached() == false)
            {
                return;
            }

            IntPtr moduleBase = memory.GetModuleBase();
            if (moduleBase == IntPtr.Zero)
            {
                return;
            }

            IntPtr localPlayer = memory.ReadPointer(IntPtr.Add(moduleBase, Offsets.LocalPlayer));
            if (localPlayer == IntPtr.Zero)
            {
                return;
            }

            // Si notre joueur est mort, on ne vise pas
            int localHealth = memory.ReadInt(IntPtr.Add(localPlayer, Offsets.Health));
            if (localHealth <= 0)
            {
                return;
            }

            int localTeam = memory.ReadInt(IntPtr.Add(localPlayer, Offsets.Team));

            // Position de notre tête (origine de la visée)
            float localHeadX = memory.ReadFloat(IntPtr.Add(localPlayer, Offsets.HeadPos));
            float localHeadY = memory.ReadFloat(IntPtr.Add(localPlayer, Offsets.HeadPos + 4));
            float localHeadZ = memory.ReadFloat(IntPtr.Add(localPlayer, Offsets.HeadPos + 8));

            int entityCount = memory.ReadInt(IntPtr.Add(moduleBase, Offsets.EntityCount));
            if (entityCount <= 1 || entityCount > MaxPlayers)
            {
                return;
            }

            IntPtr entityList = memory.ReadPointer(IntPtr.Add(moduleBase, Offsets.EntityList));
            if (entityList == IntPtr.Zero)
            {
                return;
            }

            PlayerEntity? bestTarget = null;
            float bestDistance = float.MaxValue;

            // Parcours de tous les joueurs de la partie
            for (int i = 0; i < entityCount; i++)
            {
                IntPtr entityPtr = memory.ReadPointer(IntPtr.Add(entityList, i * 4));
                if (entityPtr == IntPtr.Zero || entityPtr == localPlayer)
                {
                    continue;
                }

                int health = memory.ReadInt(IntPtr.Add(entityPtr, Offsets.Health));
                if (health <= 0 || health > 1000)
                {
                    continue;
                }

                int team = memory.ReadInt(IntPtr.Add(entityPtr, Offsets.Team));
                if (team == localTeam)
                {
                    continue;
                }

                float headX = memory.ReadFloat(IntPtr.Add(entityPtr, Offsets.HeadPos));
                float headY = memory.ReadFloat(IntPtr.Add(entityPtr, Offsets.HeadPos + 4));
                float headZ = memory.ReadFloat(IntPtr.Add(entityPtr, Offsets.HeadPos + 8));

                // Calcul de la distance 3D entre notre tête et celle de l'ennemi
                float dx = headX - localHeadX;
                float dy = headY - localHeadY;
                float dz = headZ - localHeadZ;
                float distance = (float)Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestTarget = new PlayerEntity
                    {
                        Health = health,
                        Team = team,
                        HeadX = headX,
                        HeadY = headY,
                        HeadZ = headZ
                    };
                }
            }

            if (bestTarget == null)
            {
                return;
            }

            // Calcul des différences de position vers la tête de la cible choisie
            float deltaX = bestTarget.HeadX - localHeadX;
            float deltaY = bestTarget.HeadY - localHeadY;
            float deltaZ = bestTarget.HeadZ - localHeadZ;

            // Distance horizontale (dans le plan X/Y d'AssaultCube)
            double horizontalDistance = Math.Sqrt((deltaX * deltaX) + (deltaY * deltaY));
            if (horizontalDistance < 0.0001)
            {
                return;
            }

            // Yaw : angle horizontal (dans AssaultCube, 0° correspond à -Y, donc +90°)
            float yaw = (float)(Math.Atan2(deltaY, deltaX) * (180.0 / Math.PI) + 90.0);
            if (yaw < 0f)
            {
                yaw += 360f;
            }

            // Pitch : angle vertical (dans AssaultCube, regarder vers le haut est positif)
            float pitch = (float)(Math.Atan2(deltaZ, horizontalDistance) * (180.0 / Math.PI));

            // Écriture des nouveaux angles dans la mémoire de LocalPlayer
            memory.WriteFloat(IntPtr.Add(localPlayer, Offsets.Yaw), yaw);
            memory.WriteFloat(IntPtr.Add(localPlayer, Offsets.Pitch), pitch);
        }

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);
    }
}

