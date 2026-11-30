namespace Ferroviaire
{
    // 2. Convoi hérite de ElementFerroviaire
    public class Convoi : ElementFerroviaire
    {
        // Liste protégée (non publique), accessible à TrainBanlieue et TrainExpress
        protected List<ElementFerroviaire> mesWagons = new List<ElementFerroviaire>();

        // Constructeur : reçoit son identifiant et le passe à la classe de base
        public Convoi(string identifiant) : base(identifiant)
        {
        }

        public override void Circuler()
        {
            AfficherIdentite();
            Console.WriteLine("départ du convoi !");
            foreach (ElementFerroviaire wagon in mesWagons)
            {
                wagon.Circuler();
            }
        }

        public override void RentrerAuDepot()
        {
            AfficherIdentite();
            Console.WriteLine("manœuvre de retour au dépôt");
            foreach (ElementFerroviaire wagon in mesWagons)
            {
                wagon.RentrerAuDepot();
            }
        }
    }
}
