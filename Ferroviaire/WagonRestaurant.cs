namespace Ferroviaire
{
    public class WagonRestaurant : ElementFerroviaire
    {
        public WagonRestaurant(string identifiant) : base(identifiant)
        {
        }

        public override void Circuler()
        {
            Console.Write(" ");
            AfficherIdentite();
            Console.WriteLine("service du dîner en cours");
        }

        public override void RentrerAuDepot()
        {
            AfficherIdentite();
            Console.WriteLine("Zut la vaisselle");
        }
    }
}
