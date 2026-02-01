namespace LibreriaAlbergo
{
    public class Albergo
    {
        public List<Camera> Camere { get; set; }
        public List<Cliente> Clienti { get; set; }

        public List<Prenotazione> Prenotazioni { get; set; }

        public Albergo()
        {
        }
        public Albergo(List<Camera> camere, List<Cliente> clienti, List<Prenotazione> prenotazioni)
        {
            Camere = camere;
            Clienti = clienti;
            Prenotazioni = prenotazioni;
        }

        public void AggiungiPrenotazione(Prenotazione prenotazione)
        {
            Prenotazioni.Add(prenotazione);
            //Console.WriteLine("Prenotazione Aggiunta");
        }

        public void RicercaPrenotazionePerAnnoENumero(int anno, int numeroPrenotazione)
        {
            Prenotazione prenotazioneTrovata = new Prenotazione();
            foreach (Prenotazione prenotazione in Prenotazioni)
            {
                if (prenotazione.Anno == anno && prenotazione.NumeroPrenotazione == numeroPrenotazione)
                {
                    prenotazioneTrovata = prenotazione;
                    break;
                }
            }
            if (prenotazioneTrovata != null)
            {
                Console.WriteLine($"\nPrenotazione trovata: \n" +
                    $"Numero {prenotazioneTrovata.NumeroPrenotazione}\n" +
                    $" Anno {prenotazioneTrovata.Anno}\n" +
                    $"Cliente {prenotazioneTrovata.Cliente.Nome} {prenotazioneTrovata.Cliente.Cognome}");
            }
            else
            {
                Console.WriteLine("\nPrenotazione non trovata.");
            }
        }

        public void RicercaPrenotazionePerNomeCognomeODataPrenotazione(string nome, string cognome, DateTime dataPrenotazione)
        {
            Prenotazione prenotazione = new Prenotazione();
            foreach (Prenotazione p in Prenotazioni)
            {
                if ((p.Cliente.Nome == nome && p.Cliente.Cognome == cognome) || p.DataPrenotazione.Date == dataPrenotazione.Date)
                {
                    prenotazione = p;
                    break;
                }
            }
        }

        public void ElencoPersoneAlbergo()
        {
            Console.WriteLine("Elenco Clienti dell'Albergo:");
            foreach (Cliente cliente in Clienti)
            {
                Console.WriteLine($"{cliente.Nome} {cliente.Cognome}");
            }
        }

    }
}
