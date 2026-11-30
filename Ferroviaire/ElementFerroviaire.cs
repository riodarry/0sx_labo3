namespace Ferroviaire
{
    // 1. Classe abstraite de base
    public abstract class ElementFerroviaire
    {
        // Propriété : Identifiant (get : lecture / set : écriture)
        public string Identifiant { get; set; }

        // Constructeur : reçoit l'identifiant en paramètre et l'initialise
        public ElementFerroviaire(string identifiant)
        {
            Identifiant = identifiant;
        }

        // Affiche un saut de ligne suivi de l'identifiant et du nom exact de la classe
        public void AfficherIdentite()
        {
            Console.WriteLine($"\n{Identifiant} ({this.GetType().Name})");
        }

        // Méthode abstraite : aucune implémentation ici
        public abstract void Circuler();

        // Comportement par défaut pour rentrer au dépôt
        public virtual void RentrerAuDepot()
        {
            AfficherIdentite();
            Console.WriteLine("je suis rangé sur la voie de garage");
        }
    }
}
