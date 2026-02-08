using LibreriaAlbergo;
namespace TestAlbergo
{
    [TestClass]
    public sealed class Test1
    {
        

       

        [TestMethod]
        public void Test_RicercaPrenotazionePerAnnoENumero_NonTrovata()
        {
            Albergo albergo = new Albergo();
            Prenotazione nonTrovata = albergo.RicercaPrenotazionePerAnnoENumero(2023, 99);
            Assert.IsNull(nonTrovata);
        }

        [TestMethod]
        public void Test_RicercaPrenotazionePerNomeCognomeOData_NomeCognome()
        {
            Albergo albergo = new Albergo();
            Camera c1 = new Camera(101, "Vista mare", "Singola");
            Cliente cl1 = new Cliente("Mario", "Rossi", "RSSMRA", "Roma", "RM", "m@r.it", "123");
            Prenotazione p1 = new Prenotazione(
                1, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 15),
                50, 100, cl1, c1, new List<Servizio>()
            );
            albergo.Camere.Add(c1);
            albergo.Clienti.Add(cl1);
            albergo.Prenotazioni.Add(p1);

            List<Prenotazione> risultati = albergo.RicercaPrenotazionePerNomeCognomeOData("Mario", "Rossi", DateTime.MinValue);
            Assert.AreEqual(1, risultati.Count);
            Assert.AreEqual(p1, risultati[0]);
        }

        [TestMethod]
        public void Test_RicercaPrenotazionePerNomeCognomeOData_Data()
        {
            Albergo albergo = new Albergo();
            Camera c1 = new Camera(101, "Vista mare", "Singola");
            Camera c2 = new Camera(102, "Balcone", "Doppia");
            Cliente cl1 = new Cliente("Mario", "Rossi", "RSSMRA", "Roma", "RM", "m@r.it", "123");
            Cliente cl2 = new Cliente("Luca", "Bianchi", "BNCLCU", "Milano", "MI", "l@b.it", "456");

            Prenotazione p1 = new Prenotazione(
                1, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 15),
                50, 100, cl1, c1, new List<Servizio>()
            );

            Prenotazione p2 = new Prenotazione(
                2, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 10),
                100, 0, cl2, c2, new List<Servizio>()
            );
            albergo.Camere.Add(c1);
            albergo.Clienti.Add(cl1);
            albergo.Camere.Add(c2);
            albergo.Clienti.Add(cl2);
            albergo.Prenotazioni.Add(p1);
            albergo.Prenotazioni.Add(p2);

            List<Prenotazione> risultati = albergo.RicercaPrenotazionePerNomeCognomeOData("Non", "Esiste", DateTime.Today);
            Assert.AreEqual(2, risultati.Count); // entrambe le prenotazioni hanno DataPrenotazione = Today
        }

  
        [TestMethod]
        public void Test_CalcoloCostoTotale_SenzaServizi_ZeroGiorni()
        {
            Camera c2 = new Camera(102, "Balcone", "Doppia");
            Cliente cl2 = new Cliente("Luca", "Bianchi", "BNCLCU", "Milano", "MI", "l@b.it", "456");

            Prenotazione p2 = new Prenotazione(
                2, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 10),
                100, 0, cl2, c2, new List<Servizio>()
            );

            float totale = p2.CalcolaCostoTotale();
            Assert.AreEqual(0, totale);
        }


        [TestMethod]
        public void Test_AggiuntaPrenotazioni()
        {
            Albergo albergo = new Albergo();
            albergo.Camere = new List<Camera>();
            albergo.Clienti = new List<Cliente>();
            albergo.Prenotazioni = new List<Prenotazione>();

            Camera c1 = new Camera(101, "Vista mare", "Singola");
            Camera c2 = new Camera(102, "Balcone", "Doppia");
            albergo.Camere.Add(c1);
            albergo.Camere.Add(c2);

            Cliente cl1 = new Cliente("Mario", "Rossi", "RSSMRA", "Roma", "RM", "m@r.it", "123");
            Cliente cl2 = new Cliente("Luca", "Bianchi", "BNCLCU", "Milano", "MI", "l@b.it", "456");
            albergo.Clienti.Add(cl1);
            albergo.Clienti.Add(cl2);

            Prenotazione p1 = new Prenotazione(
                1, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 15),
                50, 100, cl1, c1, new List<Servizio>()
            );

            Prenotazione p2 = new Prenotazione(
                2, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 10),
                100, 0, cl2, c2, new List<Servizio>()
            );

            albergo.Prenotazioni.Add(p1);
            albergo.Prenotazioni.Add(p2);

            Assert.AreEqual(2, albergo.Prenotazioni.Count);
        }

        [TestMethod]
        public void Test_RicercaPrenotazionePerAnnoENumero_Trovata()
        {
            Albergo albergo = new Albergo();
            albergo.Prenotazioni = new List<Prenotazione>();

            Camera c1 = new Camera(101, "Vista mare", "Singola");
            Cliente cl1 = new Cliente("Mario", "Rossi", "RSSMRA", "Roma", "RM", "m@r.it", "123");
            Prenotazione p1 = new Prenotazione(
                1, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 15),
                50, 100, cl1, c1, new List<Servizio>()
            );

            albergo.Prenotazioni.Add(p1);

            Prenotazione trovata = albergo.RicercaPrenotazionePerAnnoENumero(2024, 1);
            Assert.IsNotNull(trovata);
            Assert.AreEqual(1, trovata.NumeroPrenotazione);
            Assert.AreEqual(cl1, trovata.Cliente);
        }

        [TestMethod]
        public void Test_CalcoloCostoTotale_ConServizi()
        {
            Camera c1 = new Camera(101, "Vista mare", "Singola");
            Cliente cl1 = new Cliente("Mario", "Rossi", "RSSMRA", "Roma", "RM", "m@r.it", "123");
            Prenotazione p1 = new Prenotazione(
                1, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 15),
                50, 100, cl1, c1, new List<Servizio>()
            );

            p1.Servizi.Add(new Servizio(DateTime.Today, "Colazione", 5, 3));
            p1.Servizi.Add(new Servizio(DateTime.Today, "Spa", 1, 20));

            float totale = p1.CalcolaCostoTotale();
            Assert.AreEqual(285, totale);
        }

        [TestMethod]
        public void Test_SchedaRiassuntivaDeiCosti()
        {
            Camera c1 = new Camera(101, "Vista mare", "Singola");
            Cliente cl1 = new Cliente("Mario", "Rossi", "RSSMRA", "Roma", "RM", "m@r.it", "123");
            Prenotazione p1 = new Prenotazione(
                1, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 15),
                50, 100, cl1, c1, new List<Servizio>()
            );

            p1.Servizi.Add(new Servizio(DateTime.Today, "Colazione", 5, 3));
            p1.Servizi.Add(new Servizio(DateTime.Today, "Spa", 1, 20));

            string scheda = p1.SchedaRiassuntivaDeiCostiDellaPrenotazione();
            Assert.IsTrue(scheda.Contains("Costo Totale Prenotazione: 285"));
        }

    }
}

