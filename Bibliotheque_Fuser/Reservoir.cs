namespace Bibliotheque_Fuser
{
    /// <summary>
    /// Représente un réservoir de carburant dans la fusée.
    /// Stocke une quantité limitée de carburant (masse en kg simulés)
    /// ainsi que son type (ex : Oxygen, Hydrogen).
    /// </summary>
    public class Reservoir : IEquatable<Reservoir>
    {
        private double _quantiterMax; // capacité maximale en kg
        private double _quantiter;    // masse actuelle en kg
        private string _contenu = string.Empty;

        /// <summary> 
        /// Initialise un réservoir avec sa capacité, sa quantité initiale et son type de carburant.
        /// </summary>
        /// <param name="quantiterMax">Capacité maximale du réservoir (kg).</param>
        /// <param name="quantiter">Quantité initiale de carburant (kg).</param>
        /// <param name="contenu">Type de carburant contenu (ex : Oxygen, Hydrogen).</param>
        public Reservoir(double quantiterMax, double quantiter, string contenu)
        {
            QuantiterMax = quantiterMax;
            Quantiter = quantiter;
            Contenu = contenu;
        }

        /// <summary>
        /// Modifie la quantité de carburant dans le réservoir.<br/>
        /// La valeur est automatiquement limitée entre 0 et la capacité maximale.
        /// </summary>
        /// <param name="nouvelleQuantiter">Nouvelle masse de carburant (kg).</param>
        /// <returns>La nouvelle quantité appliquée.</returns>
        public double ChangerQuantiter(double nouvelleQuantiter)
        {
            Quantiter = nouvelleQuantiter;
            return Quantiter;
        }

        /// <summary>
        /// Compare deux réservoirs en fonction de leur contenu et de leur état.
        /// </summary>
        /// <param name="other">Autre réservoir à comparer.</param>
        /// <returns>True si les réservoirs sont identiques.</returns>
        public bool Equals(Reservoir? other)
        {
            if (other is null)
            {
                return false;
            }

            return
                _contenu == other._contenu
            &&  _quantiter == other._quantiter
            &&  _quantiterMax == other._quantiterMax;
        }

        /// <summary>
        /// Retourne un hash code basé sur le contenu et les valeurs du réservoir.
        /// </summary>
        public override int GetHashCode() => HashCode.Combine(_contenu, _quantiter, _quantiterMax);

        /// <summary>
        /// Compare deux objets pour vérifier s'ils représentent le même réservoir.
        /// </summary>
        public override bool Equals(object? obj)
        {
            Reservoir? temp = obj as Reservoir;

            if (temp is null)
            {
                return false;
            }

            return Equals(temp);
        }

        /// <summary>
        /// Capacité maximale du réservoir (kg).
        /// </summary>
        public double QuantiterMax
        {
            get => _quantiterMax;
            private set
            {
                ArgumentOutOfRangeException.ThrowIfNegative(value);
                _quantiterMax = value;
            }
        }

        /// <summary>
        /// Quantité actuelle de carburant dans le réservoir (kg).
        /// Ne peut jamais être négative ni dépasser la capacité maximale.
        /// </summary>
        public double Quantiter
        {
            get => _quantiter;
            private set
            {
                ArgumentOutOfRangeException.ThrowIfNegative(value);

                if (value > QuantiterMax)
                {
                    value = QuantiterMax;
                }

                _quantiter = value;
            }
        }

        /// <summary>
        /// Type de carburant contenu dans le réservoir.
        /// Exemple : Oxygen, Hydrogen.
        /// </summary>
        public string Contenu
        {
            get => _contenu;
            private set
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(value);
                _contenu = value;
            }
        }
    }
}