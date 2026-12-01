using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

EcrireDialogue("Héros, bienvenue dans EvasionQuest !");
EcrireDialogue("Vous êtes sur le point d'entrer dans le plus énigmatique des donjons. Ici, vous serez mis à l'épreuve avec des questions de culture spécifique.");
EcrireDialogue("En ces lieux, pas de pouvoir magique ni de triche possible, seulement des neurones et de la rapidité.");
EcrireDialogue("De ce que je peux apercevoir, vous en manquez grandement. D'ailleurs, quel est ton nom, jeune énergumène ?");
Console.WriteLine("\n========================================");
string nom;

while (true)
{
    Console.Write("Écrivez votre nom : ");
    nom = (Console.ReadLine() ?? "").Trim();

    // Vérifie que la saisie n'est pas vide ET que chaque caractère est une lettre
    if (!string.IsNullOrWhiteSpace(nom) && nom.All(char.IsLetter))
    {
        break; // C'est valide, on sort de la boucle
    }

    EcrireDialogue("Bon, on est en Grèce antique, mais on n'a pas de chiffres dans nos noms quand même !");
}

Console.WriteLine("\n========================================");
const string nomCharon = "Charon : ";
EcrireDialogue($"Bienvenue {nom}, je me nomme Charon, je suis le nocher de ce donjon et je vais te guider tout au long de ton aventure.");
EcrireDialogue($"{nomCharon}Deux options s'offrent à toi : soit tu acceptes ton destin et tu demeures tout le reste de ton existence en ces lieux, soit tu empruntes le sentier d'Hermès pour retourner dans le monde des vivants.");
EcrireDialogue($"{nomCharon}Que choisis-tu, {nom} ?");
Console.WriteLine("\n========================================");
EcrireDialogue("1) Je veux m'échapper...    2) Finalement, ça n'a pas l'air si mal ici...");

while (true)
{
    Console.Write("Votre choix : ");
    bool saisieValide = int.TryParse(Console.ReadLine(), out int choix);
    Console.WriteLine("\n========================================");

    if (saisieValide && choix == 2)
    {
        EcrireDialogue($"{nomCharon}La gloire n'est pas donnée à tout le monde, peut-être qu'ici vous trouverez la définition du courage...");
        EcrireDialogue($"{nomCharon}Prenez place ici pour l'éternité...");
        return;
    }
    else if (saisieValide && choix == 1)
    {
        EcrireDialogue($"{nomCharon}Enfin un peu d'aventure !");
        break;
    }
    else
    {
        EcrireDialogue($"{nomCharon}Vous ne répondez pas à ma question, {nom}. Réessayez (1 ou 2)...");
    }
}

// Début de l'explication
EcrireDialogue($"{nomCharon}Je vais vous expliquer comment vous échapper, alors.");
EcrireDialogue($"{nomCharon}À chaque étape de votre périple, plusieurs zones de passage vous feront face, elles sont au nombre de 4 :");
EcrireDialogue(
    "  • Les Champs-Élysées\n" +
    "  • Le Pré de l'Asphodèle\n" +
    "  • Les Îles des Bienheureux\n" +
    "  • Le Tartare"
);

EcrireDialogue($"{nomCharon}Dans chaque zone, vous devrez affronter 5 Berserkers et répondre correctement à 3 de leurs questions pour ensuite affronter leur maître et accéder à la zone suivante.");
EcrireDialogue($"{nomCharon}Faites attention, les maîtres vous poseront des questions beaucoup plus difficiles.");
EcrireDialogue($"{nomCharon}Les quatre maîtres répondent aux noms de :");
EcrireDialogue(
    "  • Rhadamanthe\n" +
    "  • Minos\n" +
    "  • Éaque\n" +
    "  • Hadès"
);

EcrireDialogue($"{nomCharon}Chaque zone sera définie par une thématique de ton choix.");
EcrireDialogue($"{nomCharon}À bientôt, {nom}...");
Console.WriteLine("\n========================================");
EcrireDialogue("\x1b[1mLES CHAMPS-ÉLYSÉES\x1b[0m");
Console.WriteLine("\n========================================");


// Différentes fonctions du code
static void EcrireDialogue(string texte, int vitesseMs = 30)
{
    for (int i = 0; i < texte.Length; i++)
    {
        // Affiche d'un bloc les séquences ANSI (ex: \x1b[1m) sans délai
        if (texte[i] == '\x1b')
        {
            int finAnsi = texte.IndexOf('m', i);
            if (finAnsi != -1)
            {
                Console.Write(texte.Substring(i, finAnsi - i + 1));
                i = finAnsi;
                continue;
            }
        }

        Console.Write(texte[i]);

        // Si le joueur appuie sur une touche pendant le défilement
        if (Console.KeyAvailable)
        {
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true); // Vide les touches en attente sans les afficher
            }
            Console.Write(texte.Substring(i + 1)); // Affiche tout le reste d'un coup
            break;
        }

        Thread.Sleep(vitesseMs);
    }
    Console.WriteLine();
}