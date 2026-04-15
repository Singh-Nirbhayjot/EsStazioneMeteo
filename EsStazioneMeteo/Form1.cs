namespace EsStazioneMeteo
{
    public partial class Form1 : Form
    {
        StazioneMeteo stazione = null;
        int giorno = 1;
        string filepath = "datistazione.csv";
        List<StazioneMeteo> stazioni = new List<StazioneMeteo>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblGiorno.Text = "Giorno: " + giorno;
        }

        private void btnAggiungi_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtNumeroStazione.Text, out int nStazione) || nStazione <= 0)
            {
                MessageBox.Show("Errore.Inserisci un numero stazione valido");
                return;
            }
            if (string.IsNullOrEmpty(txtBarometro.Text) || !double.TryParse(txtBarometro.Text, out double pressione) || pressione <= 0)
            {
                MessageBox.Show("Errore.Inserisci una misura di pressione valida");
                return;
            }
            if (!double.TryParse(txtTemp0000.Text, out double t0000))
            {
                MessageBox.Show("Temperatura 00:00 non valida.");
                return;
            }
            if (!double.TryParse(txtTemp0600.Text, out double t0600))
            {
                MessageBox.Show("Temperatura 06:00 non valida.");
                return;
            }
            if (!double.TryParse(txtTemp1200.Text, out double t1200))
            {
                MessageBox.Show("Temperatura 12:00 non valida.");
                return;
            }
            if (!double.TryParse(txtTemp1800.Text, out double t1800))
            {
                MessageBox.Show("Temperatura 18:00 non valida.");
                return;
            }
            if (string.IsNullOrEmpty(txtPluviometro.Text) || !double.TryParse(txtPluviometro.Text, out double pioggia) || pioggia < 0)
            {
                MessageBox.Show("Errore.Inserisci una quantità di pioggia valida");
                return;
            }
            if (string.IsNullOrEmpty(txtIgrometro.Text) || !double.TryParse(txtIgrometro.Text, out double umidità) || umidità <= 0)
            {
                MessageBox.Show("Errore.Inserisci una misura di umidità valida");
                return;
            }
            if (string.IsNullOrEmpty(txtAnemometro.Text) || !double.TryParse(txtAnemometro.Text, out double vento) || vento < 0)
            {
                MessageBox.Show("Errore.Inserisci una velocità di vento valida");
                return;
            }
            stazione = new StazioneMeteo(nStazione, pressione, t0000, t0600, t1200, t1800, pioggia, umidità, vento, giorno);
            foreach (string riga in stazione.Dati().Split('\n'))
            {
                lstDati.Items.Add(riga);
            }
            stazioni.Add(stazione);
            SalvaSuCSV(stazione);
            PulisciCampi();
        }
        private void SalvaSuCSV(StazioneMeteo s)
        {
            string riga = $"{s.Giorno};{s.NumeroStazione};{s.Barometro};{s.Temp00};{s.Temp06};{s.Temp12};{s.Temp18};{s.Pluviometro};{s.Igrometro};{s.Anemometro}\n";
            File.AppendAllText(filepath, riga);
        }
        private void PulisciCampi()
        {
            txtNumeroStazione.Clear();
            txtBarometro.Clear();
            txtTemp0000.Clear();
            txtTemp0600.Clear();
            txtTemp1200.Clear();
            txtTemp1800.Clear();
            txtPluviometro.Clear();
            txtIgrometro.Clear();
            txtAnemometro.Clear();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (stazione == null)
            {
                MessageBox.Show("Nessun dato da resettare");
                return;
            }
            giorno++;
            stazione = new StazioneMeteo(0, 0, 0, 0, 0, 0, 0, 0, 0, giorno);
            lblGiorno.Text = "Giorno: " + giorno;
            lstDati.Items.Clear();
            PulisciCampi();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (stazione == null)
            {
                MessageBox.Show("Inserisci prima i dati");
                return;
            }
            lstDati.Items.Clear();
            foreach (string riga in stazione.Report().Split('\n'))
            {
                lstDati.Items.Add(riga);
            }
        }

        private void btnPiovuto_Click(object sender, EventArgs e)
        {
            if (stazione == null)
            {
                MessageBox.Show("Inserisci prima i dati");
                return;
            }
            lstDati.Items.Clear();
            if (stazione.Piovuto())
            {
                lstDati.Items.Add("Giorno " + giorno + ": Oggi ha piovuto. Pioggia: " + stazione.Pluviometro + " mm");
            }
            else
                lstDati.Items.Add("Giorno " + giorno + ": Oggi non ha piovuto.");
        }
            private void btnVisualizza_Click(object sender, EventArgs e)
        {
            lstDati.Items.Clear();
            foreach (StazioneMeteo s in stazioni)
            {
                foreach (string riga in s.Dati().Split('\n'))
                {
                    lstDati.Items.Add(riga); 
                }
            }
        }
    }
}

