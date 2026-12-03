using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AssaultCubeCheat.UI
{
    public class OverlayForm : Form
    {
        private readonly List<Rectangle> _enemyBoxes = new();

        public OverlayForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;

            // Quand un programme dessine en continu (ex. 60 fois par seconde), Windows efface souvent
            // la fenêtre puis redessine chaque élément directement à l'écran, ce qui crée un clignotement.
            // Avec DoubleBuffered = true, Windows dessine toute l'image en arrière-plan dans la mémoire
            // (un brouillon invisible), puis l'affiche d'un seul coup une fois terminée : l'affichage reste fluide.
            DoubleBuffered = true;

            // Windows Forms ne gère pas facilement un fond transparent classique par-dessus d'autres fenêtres.
            // On utilise donc l'astuce du chromakey (comme un fond vert au cinéma) :
            // On peint tout le fond de la fenêtre en Magenta (rose vif), une couleur très rare dans une interface.
            BackColor = Color.Magenta;

            // On indique ensuite à Windows que tout pixel ayant exactement la couleur Magenta doit devenir
            // 100 % transparent et laisser voir ce qu'il y a derrière, tandis que tout ce qui est dessiné
            // dans d'autres couleurs (rouge, vert, blanc, bleu...) reste parfaitement visible.
            TransparencyKey = Color.Magenta;
        }

        // Empêche la fenêtre overlay de voler le focus clavier/souris au jeu
        protected override bool ShowWithoutActivation => true;

        // Ajoute les styles Windows pour la transparence et le "clic à travers" (click-through)
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x80000; // WS_EX_LAYERED : nécessaire pour la transparence
                cp.ExStyle |= 0x20;    // WS_EX_TRANSPARENT : laisse passer les clics vers le jeu
                return cp;
            }
        }

        public void UpdateOverlay(Rectangle gameRect, List<Rectangle> boxes)
        {
            if (Bounds != gameRect)
            {
                Bounds = gameRect;
            }

            _enemyBoxes.Clear();

            if (boxes != null)
            {
                for (int i = 0; i < boxes.Count; i++)
                {
                    _enemyBoxes.Add(boxes[i]);
                }
            }

            // Demande à Windows Forms de rappeler OnPaint()
            Invalidate();
        }

        public void ClearBoxes()
        {
            if (_enemyBoxes.Count > 0)
            {
                _enemyBoxes.Clear();
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (CheatState.Wallhack == false)
            {
                return;
            }

            using Pen redPen = new Pen(Color.Red, 2);

            for (int i = 0; i < _enemyBoxes.Count; i++)
            {
                e.Graphics.DrawRectangle(redPen, _enemyBoxes[i]);
            }
        }
    }
}
