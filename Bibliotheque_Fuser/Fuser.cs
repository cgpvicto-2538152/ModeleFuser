namespace Bibliotheque_Fuser
{

    public class Fuser
    {
        private string _nomFuser = "";
        private Moteur[]? _moteur;
        private Reservoir[]? _reservoirs; 

        public Fuser(string nomFuser, Moteur[] moteur, Reservoir[] reservoirs)
        {
            NomFuser = nomFuser;
            Moteur = moteur;
            Reservoirs = reservoirs;
        }

        public string NomFuser
        {
            get => _nomFuser;
            private set
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(value);
                _nomFuser = value;
            }
        }
        public Moteur[] Moteur
        {
            get => _moteur!;
            private set
            {
                ArgumentOutOfRangeException.ThrowIfZero(value.Length);
                _moteur = value;
            }
        }
        public Reservoir[] Reservoirs
        {
            get => _reservoirs!;
            private set
            {
                ArgumentOutOfRangeException.ThrowIfZero(value.Length);
                _reservoirs = value;
            }
        }
    }
}