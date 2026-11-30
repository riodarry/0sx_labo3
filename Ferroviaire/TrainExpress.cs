namespace Ferroviaire
{
    // 4. TrainExpress hérite de Convoi
    public class TrainExpress : Convoi
    {
        public bool HauteVitesse { get; private set; } = true;

        public TrainExpress(string identifiant) : base(identifiant)
        {
            mesWagons.Add(new Locomotive("LOC-99"));
            mesWagons.Add(new WagonRestaurant("RESTO-1"));
        }

        public void StopHauteVitesse()
        {
            AfficherIdentite();
            HauteVitesse = false;
            Console.WriteLine("vitesse réduite");
        }
    }
}
