using Bibliotheque_Fuser;

namespace ModeleFuser
{
    public partial class Form1 : Form
    {
        private ControlleurFuser controlleur;
        private Fuser fuser;

        public Form1()
        {
            InitializeComponent();

            Moteur[] moteurs =
            [
                new(),
            ];

            Reservoir[] reservoirs =
            [
                new(12000, 0, "Oxygen"),
                new(2000, 0, "Hydrogen")
            ];

            fuser = new Fuser(
                "FuserTest",
                moteurs,
                reservoirs
            );

            controlleur = new ControlleurFuser(fuser);

            contenu1.Text = controlleur.GetReservoirContenu(fuser.Reservoirs[0]);
            trackBar1.Maximum = (int)controlleur.GetReservoirMaxSize(fuser.Reservoirs[0]);

            contenu2.Text = controlleur.GetReservoirContenu(fuser.Reservoirs[1]);
            trackBar2.Maximum = (int)controlleur.GetReservoirMaxSize(fuser.Reservoirs[1]);

            UpdateUI();

        }
        private void UpdateUI()
        {
            statMasse1.Text = controlleur.GetReservoirQuantiter(fuser.Reservoirs[0], ControlleurFuser.Format.MASSE).ToString() + " Kg";
            statMasse2.Text = controlleur.GetReservoirQuantiter(fuser.Reservoirs[1], ControlleurFuser.Format.MASSE).ToString() + " Kg";

            statPourcent1.Text = controlleur.GetReservoirQuantiter(fuser.Reservoirs[0], ControlleurFuser.Format.POURCENTAGE).ToString("F2") + " %";
            statPourcent2.Text = controlleur.GetReservoirQuantiter(fuser.Reservoirs[1], ControlleurFuser.Format.POURCENTAGE).ToString("F2") + " %";

            double ratioAccepter = controlleur.GetMargeAccepter();
            double ratioVoulu = controlleur.GetRatioVoulu();
            
            labelMargeAccepter.Text = $"Marge accepter +- {ratioAccepter}";
            labelRatioDesirer.Text = $"Ratio voulu : {ratioVoulu} ( {ratioVoulu - ratioAccepter*ratioVoulu} <> {ratioVoulu + ratioAccepter*ratioVoulu} )";
            mixeRatio.Text = "Ratio : " + controlleur.GetInstantRatio().ToString("F3");
        }

        private void trackBar1_ValueChanged(object sender, EventArgs e)
        {
            controlleur.SetQuantiterReservoir(fuser.Reservoirs[0], trackBar1.Value);
            UpdateUI();
        }

        private void trackBar2_ValueChanged(object sender, EventArgs e)
        {
            controlleur.SetQuantiterReservoir(fuser.Reservoirs[1], trackBar2.Value);
            UpdateUI();
        }

        private void launchButton_Click(object sender, EventArgs e)
        {
            bool ok = controlleur.VerifierLaunch();
            if (ok)
            {
                MessageBox.Show("Ratio Correct");
            }
            else
            {
                MessageBox.Show("Ration Incorrect");
            }
        }
    }
}