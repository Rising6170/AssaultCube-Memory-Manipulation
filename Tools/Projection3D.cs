using System.Drawing;

namespace AssaultCubeCheat.Tools
{
    public static class Projection3D
    {
        /// <summary>
        /// Convertit une position 3D du monde du jeu en coordonnées 2D sur l'écran.
        /// Retourne true si le point est devant la caméra, false sinon.
        /// explications : https://zero-irp.github.io/ViewProj-Blog/part-6-w2s/
        /// </summary>
        public static bool WorldToScreen(
            float[] matrix,
            float x,
            float y,
            float z,
            int screenWidth,
            int screenHeight,
            out Point screenPos)
        {
            screenPos = Point.Empty;

            if (matrix == null || matrix.Length < 16 || screenWidth <= 0 || screenHeight <= 0)
            {
                return false;
            }

            // Multiplication avec la ViewMatrix OpenGL (4x4 stockée en colonnes)
            float clipX = (x * matrix[0]) + (y * matrix[4]) + (z * matrix[8]) + matrix[12];
            float clipY = (x * matrix[1]) + (y * matrix[5]) + (z * matrix[9]) + matrix[13];
            float clipW = (x * matrix[3]) + (y * matrix[7]) + (z * matrix[11]) + matrix[15];

            // Si clipW est trop petit ou négatif, l'ennemi est derrière nous
            if (clipW < 0.1f)
            {
                return false;
            }

            // Passage en coordonnées normalisées (entre -1 et 1)
            float ndcX = clipX / clipW;
            float ndcY = clipY / clipW;

            // Conversion vers les pixels de la fenêtre Windows (Y=0 est en haut)
            float screenX = (screenWidth / 2f) * (1f + ndcX);
            float screenY = (screenHeight / 2f) * (1f - ndcY);

            screenPos = new Point((int)screenX, (int)screenY);
            return true;
        }
    }
}
