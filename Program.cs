// See https://aka.ms/new-console-template for more information
/*
Console.WriteLine("Bitte, gib deinen Vornamen ein:");
var vorname = Console.ReadLine();
Console.WriteLine("Bitt, gib deinen Nachnamen ein:");
var nachname = Console.ReadLine();
Console.WriteLine("Hallo " + vorname + " " + nachname);
*/

/*
bool fernsehn = true;
bool chips = true;
bool kino = false;
bool popcorn = false;


bool szenario1 = fernsehn && chips && !(kino && popcorn);
bool szenario2 = fernsehn || chips || !kino || !popcorn;
bool szenario3 = fernsehn && chips && !(kino || !popcorn);

Console.WriteLine(szenario1 + "\n" + szenario2 + "\n" + szenario3);
*/
/*
Console.WriteLine("Freundin da? (true, false):");
bool freundinDa = bool.Parse(Console.ReadLine());
if (freundinDa == true)
{
    Console.WriteLine("Kanal, auf dem Titanic läuft:");
    int kanal = int.Parse(Console.ReadLine());
    Console.WriteLine("Tja, heute wird Titanic angesehen. Kanal: " + kanal);
}
else
{
    Console.WriteLine("Horror (true) oder Action (false)?");
    bool horror = bool.Parse(Console.ReadLine());
    if (horror)
        Console.WriteLine("Gute Wahl, heute wirds gruselig.");
    else
        Console.WriteLine("Ein guter Actionfilm ist immer toll.");
}
*/
/*
Console.WriteLine("Willst du Horror (true), Action/Thriller (false):");
bool film = bool.Parse(Console.ReadLine());
string ergebnis = film ? "Horror" : "Action";
if (!film)
{
    Console.WriteLine("Action (true) Thriller (false)");
    bool zweiteAbfrage = bool.Parse(Console.ReadLine());
    ergebnis = zweiteAbfrage ? "Action" : "Thriller";
}
Console.WriteLine(ergebnis);
*/

Console.WriteLine("Bitte Monat (1-12) eingeben:");
int monat = int.Parse(Console.ReadLine());
switch (monat)
{
    case 1:
        Console.WriteLine("Januar");
        break;
    case 2:
        Console.WriteLine("Februar");
        break;
    case 3:
        Console.WriteLine("März");
        break;
    case 4:
    case 5:
        Console.WriteLine("April oder Mai");
        break;
    case 6:
        Console.WriteLine("Juni");
        break;
    case 7:
        Console.WriteLine("Juli");
        break;
    case 8:
        Console.WriteLine("August");
        break;
    case 9:
        Console.WriteLine("September");
        break;
    case 10:
        Console.WriteLine("Oktober");
        break;
    case 11:
        Console.WriteLine("November");
        break;
    case 12:
        Console.WriteLine("Dezember");
        break;
    default:
        Console.WriteLine("Ein Komiker");
        break;
}
