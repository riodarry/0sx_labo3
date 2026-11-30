namespace Ferroviaire
{
    // 6. Gare
    public class Gare
    {
        private List<ElementFerroviaire> lesTrains = new List<ElementFerroviaire>();

        public Gare()
        {
            lesTrains.Add(new TrainBanlieue("EXO-101"));
            lesTrains.Add(new TrainExpress("VIA-500"));
        }

        // NOTE : la suite de l'énoncé (page 6) n'était pas visible sur les photos.
        // Ces deux méthodes sont une interprétation : à ajuster selon l'énoncé exact.
        public void OuvrirGare()
        {
            Console.WriteLine("=== OUVERTURE DE LA GARE ===");
            foreach (ElementFerroviaire train in lesTrains)
            {
                train.Circuler();
            }
        }

        public void FermerGare()
        {
            Console.WriteLine("\n=== FERMETURE DE LA GARE ===");
            foreach (ElementFerroviaire train in lesTrains)
            {
                if (train is TrainExpress express)
                {
                    express.StopHauteVitesse();
                }
                train.RentrerAuDepot();
            }
        }
    }
}
