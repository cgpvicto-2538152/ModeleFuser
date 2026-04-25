using System.Data;

namespace Bibliotheque_Fuser
{
    public class Moteur
    {
        // Les moteurs fusée utilisant Hydrogène/Oxygène liquide pour moteur(LH2/LOX)
        // fonctionnent avec un ratio de masse d'environ 6:1.
        // ~6 kg d'Oxygène pour 1 kg d'Hydrogène.
        public double RatioOxygenHydrogen = 6.0; 

        // Marge de difference en pourcentage accepter pour etre valide.
        public double MargeErreurAccepter = 0.03; // 3 %
    }
}