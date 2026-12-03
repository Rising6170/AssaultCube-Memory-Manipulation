namespace AssaultCubeCheat.Memory
{

    //classe du joueur déduite par nous même (seulement les attributs dont ont a besoin pour notre logiciel de triche)
    public class PlayerEntity
    {
        public int Health; //points de vie
        public int Team; //index de l'équipe du joueur

        public float HeadX; //coordonnée X de la tête du joueur
        public float HeadY; //coordonnée Y
        public float HeadZ; //coordonnée Z

        public float FeetX; //coordonnée X des pieds du joueur
        public float FeetY; //coordonnée Y
        public float FeetZ; //coordonnée Z
    }
}