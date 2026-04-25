namespace Bibliotheque_Fuser
{
    /// <summary>
    /// Contrôleur principal de la fusée.
    /// Gère l'accès aux réservoirs, au moteur et les vérifications de lancement.
    /// Sert d'intermédiaire entre la logique métier (Fuser) et l'interface utilisateur.
    /// </summary>
    public class ControlleurFuser
    {
        private Fuser _fuser = null!;

        /// <summary>
        /// Format d'affichage ou d'interprétation des données des réservoirs.
        /// </summary>
        public enum Format
        {
            /// <summary>
            /// Valeur en pourcentage du remplissage du réservoir.
            /// </summary>
            POURCENTAGE,

            /// <summary>
            /// Valeur brute en masse (kg simulés).
            /// </summary>
            MASSE
        }

        /// <summary>
        /// Initialise le contrôleur avec une instance de fusée valide.
        /// </summary>
        /// <param name="fuser">Instance de la fusée à contrôler.</param>
        public ControlleurFuser(Fuser fuser)
        {
            ArgumentNullException.ThrowIfNull(fuser);
            Fuser = fuser;
        }

        /// <summary>
        /// Retourne le type de carburant contenu dans un réservoir.
        /// </summary>
        /// <param name="reservoir">Réservoir cible.</param>
        /// <returns>Nom du contenu (ex: Oxygen, Hydrogen).</returns>
        public string GetReservoirContenu(Reservoir reservoir)
        {
            ArgumentNullException.ThrowIfNull(reservoir);
            return reservoir.Contenu;
        }

        /// <summary>
        /// Retourne la capacité maximale d'un réservoir.
        /// </summary>
        /// <param name="reservoir">Réservoir cible.</param>
        /// <returns>Capacité maximale en unités simulées.</returns>
        public double GetReservoirMaxSize(Reservoir reservoir)
        {
            ArgumentNullException.ThrowIfNull(reservoir);
            return reservoir.QuantiterMax;
        }

        /// <summary>
        /// Retourne la quantité de carburant d'un réservoir selon le format demandé.
        /// </summary>
        /// <param name="reservoir">Réservoir cible.</param>
        /// <param name="format">Format MASSE ou POURCENTAGE.</param>
        /// <returns>Quantité convertie selon le format choisi.</returns>
        public double GetReservoirQuantiter(Reservoir reservoir, Format format)
        {
            ArgumentNullException.ThrowIfNull(reservoir);

            if (format == Format.MASSE)
            {
                return reservoir.Quantiter;
            }

            if (format == Format.POURCENTAGE)
            {
                return reservoir.Quantiter / reservoir.QuantiterMax * 100;
            }

            throw new ArgumentException("Format invalide");
        }

        /// <summary>
        /// Retourne le ratio carburant/comburant requis par un moteur.
        /// </summary>
        /// <param name="moteur">Moteur de la fusée.</param>
        /// <returns>Ratio Oxygène / Hydrogène.</returns>
        public double GetRatioMoteur(Moteur moteur)
        {
            ArgumentNullException.ThrowIfNull(moteur);
            return moteur.RatioOxygenHydrogen;
        }

        /// <summary>
        /// Retourne le ratio carburant/comburant attendu par le moteur principal de la fusée.
        /// </summary>
        /// <returns>Ratio cible Oxygène / Hydrogène.</returns>
        public double GetRatioVoulu()
        {
            return Fuser.Moteur[0].RatioOxygenHydrogen;
        }

        /// <summary>
        /// Calcule le ratio instantané entre l'oxygène et l'hydrogène
        /// actuellement présents dans les réservoirs de la fusée.
        /// </summary>
        /// <returns>
        /// Ratio Oxygène / Hydrogène calculé à partir des quantités actuelles.
        /// Retourne 0 si une valeur est invalide ou si un réservoir est vide.
        /// </returns>
        public double GetInstantRatio()
        {
            double oxy = GetReservoirQuantiter(Fuser.Reservoirs[0], Format.MASSE);
            double hyd = GetReservoirQuantiter(Fuser.Reservoirs[1], Format.MASSE);

            if (double.IsNaN(oxy) || double.IsNaN(hyd))
                return 0;

            if (oxy == 0 || hyd == 0)
                return 0;

            return oxy / hyd;
        }

        /// <summary>
        /// Retourne la marge d'erreur acceptable définie par le moteur
        /// pour le mélange carburant/comburant.
        /// </summary>
        /// <returns>Tolérance relative (ex: 0.05 = 5%).</returns>
        public double GetMargeAccepter()
        {
            return Fuser.Moteur[0].MargeErreurAccepter;
        }

        /// <summary>
        /// Vérifie si la fusée peut être lancée.
        /// Compare le ratio réel des réservoirs avec le ratio attendu du moteur.
        /// Une tolérance de 5% est acceptée pour simuler une marge réaliste.
        /// </summary>
        /// <returns>True si le mélange est valide, sinon False.</returns>
        public bool VerifierLaunch()
        {
            double tolerance = GetMargeAccepter();

            double ratio = GetInstantRatio();

            double ratioMixe = GetRatioVoulu();

            return Math.Abs(ratio - ratioMixe) / ratioMixe < tolerance;
        }

        /// <summary>
        /// Modifie la quantité de carburant dans un réservoir.
        /// La valeur est automatiquement limitée entre 0 et la capacité maximale.
        /// </summary>
        /// <param name="reservoir">Réservoir à modifier.</param>
        /// <param name="quantiter">Nouvelle quantité de carburant.</param>
        /// <returns>Nouvelle quantité appliquée.</returns>
        public double SetQuantiterReservoir(Reservoir reservoir, int quantiter)
        {
            ArgumentNullException.ThrowIfNull(reservoir);
            ArgumentOutOfRangeException.ThrowIfNegative(quantiter);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(quantiter, reservoir.QuantiterMax);

            return reservoir.ChangerQuantiter(quantiter);
        }

        /// <summary>
        /// Instance de la fusée contrôlée par ce contrôleur.
        /// </summary>
        public Fuser Fuser
        {
            get => _fuser;
            private set
            {
                ArgumentNullException.ThrowIfNull(value);
                _fuser = value;
            }
        }
    }
}