namespace LibreriaAlbergo
{
    public class Prenotazione
    {
        public int NumeroPrenotazione { get; set; }
        public int Anno { get; set; }

        public DateTime DataPrenotazione { get; set; }
        public DateTime DataDal { get; set; }
        public DateTime DataAl { get; set; }

        public  float TariffaGiornaliera { get; set; }
        public float Caparra { get; set; }

        public Cliente Cliente { get; set; }
        public Camera Camera { get; set; }

        public List<Servizio> Servizi { get; set; }

        public Prenotazione()
        {
        }

        public Prenotazione (int numeroPrenotazione, int anno, DateTime dataPrenotazione, DateTime dataDal, DateTime dataAl, float tariffaGiornaliera, float caparra, Cliente cliente, Camera camera, List<Servizio> servizi)
        {
            NumeroPrenotazione = numeroPrenotazione;
            Anno = anno;
            DataPrenotazione = dataPrenotazione;
            DataDal = dataDal;
            DataAl = dataAl;
            TariffaGiornaliera = tariffaGiornaliera;
            Caparra = caparra;
            Cliente = cliente;
            Camera = camera;
            Servizi = servizi;
        }
        public void SchedaRiassuntivaDellaPrenotazione(Prenotazione prenotazione)
        {
            Console.WriteLine($"\nScheda Riassuntiva Prenotazione:\n" +
                $"Numero Prenotazione: {prenotazione.NumeroPrenotazione}\n" +
                $"Anno: {prenotazione.Anno}\n" +
                $"Data Prenotazione: {prenotazione.DataPrenotazione.ToShortDateString()}\n" +
                $"Data Dal: {prenotazione.DataDal.ToShortDateString()}\n" +
                $"Data Al: {prenotazione.DataAl.ToShortDateString()}\n" +
                $"Tariffa Giornaliera: {prenotazione.TariffaGiornaliera}\n" +
                $"Caparra: {prenotazione.Caparra}\n" +
                $"Cliente: {prenotazione.Cliente.Nome} {prenotazione.Cliente.Cognome}\n" +
                $"Camera Numero: {prenotazione.Camera.NumeroCamera}\n" +
                $"Servizi Aggiuntivi:");

            foreach (Servizio servizio in prenotazione.Servizi)
            {
                Console.WriteLine($"\nServizio: {servizio.Descrizione}\n" +
                    $" Data: {servizio.Data.ToShortDateString()}\n" +
                    $" Quantità: {servizio.Quantita}\n" +
                    $"Prezzo Unitario: {servizio.PrezzoUnitario}");
            }
        }

        public void SchedaRiassuntivaDeiCostiDellaPrenotazione()
        {
            float costoSoggiorno = TariffaGiornaliera * (DataAl - DataDal).Days;
            float costoServizi = 0;
            foreach (Servizio servizio in Servizi)
            {
                costoServizi += servizio.PrezzoUnitario * servizio.Quantita;
            }
            float costoTotale = costoSoggiorno + costoServizi;
            Console.WriteLine($"\nScheda Riassuntiva Costi Prenotazione:\n" +
                $"Costo Soggiorno: {costoSoggiorno}\n" +
                $"Costo Servizi Aggiuntivi: {costoServizi}\n" +
                $"Caparra Versata: {Caparra}\n" +
                $"Costo Totale Prenotazione: {costoTotale}");
        }

    }
}