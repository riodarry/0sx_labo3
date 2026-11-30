namespace Ferroviaire
{
    public class Locomotive : ElementFerroviaire
    {
        public Locomotive(string identifiant) : base(identifiant)
        {
        }

        public override void Circuler()
        {
            Console.Write(" ");
            AfficherIdentite();
            Console.WriteLine("Tchou-tchou ! Pleine puissance");
        }

        // RentrerAuDepot : comportement par défaut (hérité, non redéfini)
    }
}
