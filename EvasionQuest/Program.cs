EcrireDialogue("Héros, Bienvenue dans EvasionQuest !");
EcrireDialogue("Vous êtes sur le point de rentrer dans le plus énigmatique des donjons, ici vous serez mis à l'épreuve avec des questions de culture spécifique.");
EcrireDialogue("En ces lieux, pas de pouvoir magique ou de triche possible, seulement des neurones et de la rapidité.");
EcrireDialogue("De ce que je peux apercevoir, vous en manquez grandement. D'ailleurs, quel est ton nom jeune énergumène ?");
Console.WriteLine("\n========================================");
string nom;

while (true)
{
    Console.Write("Écrivez votre nom : ");
    nom = Console.ReadLine() ?? "";

    // Vérifie que la saisie n'est pas vide ET que chaque caractère est une lettre
    if (!string.IsNullOrWhiteSpace(nom) && nom.All(char.IsLetter))
    {
        break; // C'est valide, on sort de la boucle
    }

    EcrireDialogue("Bon est en Grèce Antique mais on as pas de chiffre dans nos nom quand même.");
}

Console.WriteLine("\n========================================");
string nom_c = "Charon : ";
EcrireDialogue($"Bienvenue {nom}, je me nomme Charon, je suis le nocher de ce donjon, je vais te guider tout le long de ton aventure.");
EcrireDialogue("Deux options s'offrent à toi : soit tu acceptes ton destin et tu demeures tout le reste de ton existence en ces lieux, ou bien tu empruntes le sentier d'Hermès pour retourner dans le monde des vivants.");
EcrireDialogue($"Que choisis-tu {nom} ?");
Console.WriteLine("\n========================================");
EcrireDialogue("1) Je veux m'échapper ...    2) Finalement ça m'a l'air pas si mal ici...");

while (true)
{
    int.TryParse(Console.ReadLine(), out int choix);
    Console.WriteLine("\n========================================");

    if (choix == 2)
    {
        EcrireDialogue($"{nom_c}La gloire n'est pas donnée à tout le monde, peut-être qu'ici vous trouverez la définition du courage...");
        EcrireDialogue($"{nom_c}Prenez place ici pour l'éternité...");
        return;
    }
    else if (choix == 1)
    {
        EcrireDialogue($"{nom_c}Enfin un peu d'aventure !");
        break;
    }
    else
    {
        EcrireDialogue($"{nom_c}Vous ne répondez pas à ma question, {nom}. Réessayez (1 ou 2)...");
    }
}


//Différente Fonction du code.
static void EcrireDialogue(string texte, int vitesseMs = 30)
{
    for (int i = 0; i < texte.Length; i++)
    {
        Console.Write(texte[i]);

        // Si le joueur appuie sur une touche pendant le défilement
        if (Console.KeyAvailable)
        {
            Console.ReadKey(true); // Consomme la touche sans l'afficher
            Console.Write(texte.Substring(i + 1)); // Affiche tout le reste d'un coup
            break;
        }

        Thread.Sleep(vitesseMs);
    }
    Console.WriteLine();
}