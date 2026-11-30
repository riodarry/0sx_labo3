namespace Ferroviaire
{
    public class WagonPassagers : ElementFerroviaire
    {
        public int NbPassagers { get; set; }
        public TrainBanlieue TrainParent { get; set; }

        public WagonPassagers(string identifiant, int nbPassagers, TrainBanlieue trainParent)
            : base(identifiant)
        {
            NbPassagers = nbPassagers;
            TrainParent = trainParent;
        }

        public override void Circuler()
        {
            Console.Write(" ");
            AfficherIdentite();
            Console.WriteLine($"Je transporte {NbPassagers} passagers");
        }

        public override void RentrerAuDepot()
        {
            // Conserve le comportement par défaut du parent (ElementFerroviaire)
            base.RentrerAuDepot();
            TrainParent.TotalPassagers += NbPassagers;
        }
    }
}
