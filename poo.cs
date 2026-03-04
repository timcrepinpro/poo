using System;

class Compte {
    public int numero;
    public string nom;
    public double solde;

    public Compte(int numero, string nom, double solde) {
        this.numero = numero;
        this.nom = nom;
        this.solde = solde;
    }

    public void deposer(double montant) {
        this.solde += montant;
    }

    public void retirer(double montant) {
        this.solde -= montant;
    }
}

public class Program {
    public static void Main() {
        string nom;
        int numero;
        int choix;
        Compte compte = null; 

        while (true) {
            Console.WriteLine("1. Créer un compte\n2. Déposer\n3. Retirer\n4. Afficher le solde\n 5. Quitter");
            choix = int.Parse(Console.ReadLine());

            switch (choix) {
                case 1:
                    Console.WriteLine("Entrez votre nom :");
                    nom = Console.ReadLine();
                    Console.WriteLine("Entrez le numéro de compte :");
                    numero = int.Parse(Console.ReadLine());
                    compte = new Compte(numero, nom, 0); 
                    Console.WriteLine("Compte créé avec succès !");
                    break;

                case 2:
                    if (compte == null) { 
                        Console.WriteLine("Aucun compte créé !");
                        break;
                    }
                    Console.WriteLine("votre numro de comte ?");
                    numero = int.Parse(Console.ReadLine());
                    Console.WriteLine("Montant à déposer :");
                    double montantD = double.Parse(Console.ReadLine());
                    compte.deposer(montantD);
                    Console.WriteLine("Nouveau solde : " + compte.solde);
                    break;

                case 3:
                    if (compte == null) {
                        Console.WriteLine("Aucun compte créé !");
                        break;
                    }
                    Console.WriteLine("Montant à retirer :");
                    double montantR = double.Parse(Console.ReadLine());
                    compte.retirer(montantR);
                    Console.WriteLine("Nouveau solde : " + compte.solde);
                    break;

                case 4:
                    if (compte == null) {
                        Console.WriteLine("Aucun compte créé !");
                        break;
                    }
                    Console.WriteLine("Solde : " + compte.solde);
                    break;

                case 5:
                    Console.WriteLine("Au revoir !");
                    return;

                default:
                    Console.WriteLine("Choix invalide !");
                    break;
            } 
        } 
    }
}