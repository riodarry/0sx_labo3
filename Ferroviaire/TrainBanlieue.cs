namespace Ferroviaire
{
    // 3. TrainBanlieue hérite de Convoi
    public class TrainBanlieue : Convoi
    {
        public int TotalPassagers { get; set; } = 0;

        public TrainBanlieue(string identifiant) : base(identifiant)
        {
            mesWagons.Add(new WagonVelo("W3"));
            // Le train se passe lui-même (this) pour que chaque wagon connaisse son TrainParent
            mesWagons.Add(new WagonPassagers("W1", 45, this));
            mesWagons.Add(new WagonPassagers("W2", 60, this));
        }

        public override void RentrerAuDepot()
        {
            // Exécute d'abord le comportement du parent (Convoi)
            base.RentrerAuDepot();
            Console.WriteLine($"\nBilan de la journée pour {Identifiant} : {TotalPassagers} passagers transportés.");
        }
    }
}
