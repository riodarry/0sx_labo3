namespace Ferroviaire
{
    public class WagonVelo : ElementFerroviaire
    {
        public WagonVelo(string identifiant) : base(identifiant)
        {
        }

        public override void Circuler()
        {
            Console.Write(" ");
            AfficherIdentite();
            Console.WriteLine("les vélos sont bien attachés");
        }

        // RentrerAuDepot : comportement par défaut (hérité, non redéfini)
    }
}
