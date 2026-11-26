
using System;
using System.IO;
using System.Globalization;

string bidea = Path.Combine(AppContext.BaseDirectory, "jokoak.txt");

// Fitxategia ez badago, hasierako 8 jokoak sortu
if (!File.Exists(bidea))
{
    string[] hasierakoJokoak =
    {
        "GTA III-Claude-GTA3_PS2-true-2001/10/22-24,95€",
        "GTA Vice City-Tommy Vercetti-GTAVC_PS2-true-2002/10/29-29,90€",
        "GTA San Andreas-Carl Johnson-GTASA_PS2-true-2004/10/26-45,50€",
        "GTA Liberty City Stories-Toni Cipriani-GTALCS_PSP-false-2005/10/24-12,30€",
        "GTA IV-Niko Bellic-GTA4_PS3-true-2008/04/29-15,20€",
        "GTA Chinatown Wars-Huang Lee-GTACW_NDS-false-2009/03/17-18,75€",
        "GTA V-Michael/Franklin/Trevor-GTA5_PS3-true-2013/09/17-19,99€",
        "GTA VI-Lucia/Jason-GTA6_PS5-true-2026/11/19-79,99€"
    };

    File.WriteAllLines(bidea, hasierakoJokoak);
}

Console.WriteLine("========== GTA BILDUMA ==========");

Console.WriteLine("1. Erakutsi joko guztien datuak");
Console.WriteLine("2. Kalkulatu joko baten bilduma-balioa");
Console.WriteLine("3. Gehitu joko bat");
Console.WriteLine("4. Ezabatu joko bat");
Console.WriteLine("0. Irten");
Console.WriteLine("Aukeratu: ");

int zbb = int.Parse(Console.ReadLine());

while (zbb != 0)
{
    switch (zbb)
    {
        case 1:
            erakutzidatuak();
            break;

        case 2:
            kalkulatubildumabalioa();
            break;

        case 3:
            gehitujokoa();
            break;

        case 4:
            ezabatu();
            break;

        default:
            Console.WriteLine("Eman duzun aukera ez dago.");
            break;
    }

    Console.WriteLine("\nAukeratu beste aukera bat:");
    zbb = int.Parse(Console.ReadLine());
}

Console.WriteLine("Irten zara");


// Joko baten bilduma-balioa kalkulatu
void kalkulatubildumabalioa()
{
    erakutzidatuak();

    Console.WriteLine("\nZein jokoren balioa kalkulatu nahi duzu?");
    string kodea = Console.ReadLine();

    string[] aldagaiak = itzulikokalkulatzekoaldagaiak(kodea);

    if (aldagaiak.Length == 0)
    {
        Console.WriteLine("Kode hori ez da aurkitu.");
        return;
    }

    bool saga = bool.Parse(aldagaiak[0]);

    DateTime data = DateTime.ParseExact(
        aldagaiak[1],
        "yyyy/MM/dd",
        CultureInfo.InvariantCulture
    );

    double balioa = double.Parse(
        aldagaiak[2].Replace("€", "").Trim(),
        CultureInfo.GetCultureInfo("es-ES")
    );

    double gehikuntza = 1.50;

    if (saga == true)
    {
        gehikuntza = 3.00;
    }

    int urteak = DateTime.Now.Year - data.Year;

    double balioa_berria = (urteak * gehikuntza) + balioa;

    Console.WriteLine($"Bildumaren gaurko balioa: {balioa_berria:F2}€");
    Console.WriteLine($"Guztira hazi da: {balioa_berria - balioa:F2}€");
}


// Joko guztiak erakutsi
void erakutzidatuak()
{
    string[] lerroak_orig = File.ReadAllLines("jokoak.txt");

    Console.WriteLine("\n| Izenburua | Protagonista | Kodea | Saga nagusikoa? | Data | Balioa |");

    for (int i = 0; i < lerroak_orig.Length; i++)
    {
        string[] zatiak = lerroak_orig[i].Split('-');

        if (zatiak.Length == 6)
        {
            Console.WriteLine($"{zatiak[0]} | {zatiak[1]} | {zatiak[2]} | {zatiak[3]} | {zatiak[4]} | {zatiak[5]}");
        }
    }

    Console.WriteLine("\nGuztira jokoak: " + lerroak_orig.Length);
}


// Kalkulatzeko behar diren datuak bilatu
string[] itzulikokalkulatzekoaldagaiak(string kodea)
{
    string[] lerroak = File.ReadAllLines(bidea);

    for (int i = 0; i < lerroak.Length; i++)
    {
        string[] zatiak = lerroak[i].Split('-');

        if (zatiak.Length == 6 && zatiak[2] == kodea)
        {
            string[] aldagaiak = new string[3];

            aldagaiak[0] = zatiak[3];
            aldagaiak[1] = zatiak[4];
            aldagaiak[2] = zatiak[5];

            return aldagaiak;
        }
    }

    return new string[0];
}


// Joko berria gehitu
void gehitujokoa()
{
    Console.WriteLine("Jokoaren izena:");
    string berria = Console.ReadLine();

    Console.WriteLine("Protagonistaren izena:");
    berria = berria + "-" + Console.ReadLine();

    Console.WriteLine("Jokoaren kodea:");
    berria = berria + "-" + Console.ReadLine();

    Console.WriteLine("Saga nagusikoa da? (true/false)");
    berria = berria + "-" + Console.ReadLine();

    Console.WriteLine("Argitaratze-data (yyyy/MM/dd):");
    berria = berria + "-" + Console.ReadLine();

    Console.WriteLine("Oinarri-balioa (adibidez 24,95):");
    berria = berria + "-" + Console.ReadLine() + "€";

    string[] lerroa = { berria };

    File.AppendAllLines(bidea, lerroa);

    Console.WriteLine("Jokoa gehitu da.");
}


// Jokoa ezabatu
void ezabatu()
{
    string[] lerroak_orig = File.ReadAllLines(bidea);

    Console.WriteLine("Aukeratu ezabatu nahi duzun jokoaren kodea:");
    string kodea = Console.ReadLine();

    int kont = 0;

    string[] lerroak_amaieran = new string[lerroak_orig.Length];

    for (int i = 0; i < lerroak_orig.Length; i++)
    {
        string[] zatiak = lerroak_orig[i].Split('-');

        if (zatiak.Length == 6 && zatiak[2] != kodea)
        {
            lerroak_amaieran[kont] = lerroak_orig[i];
            kont++;
        }
    }

    if (kont == lerroak_orig.Length)
    {
        Console.WriteLine("Ez da kode hori aurkitu.");
    }
    else
    {
        string[] azken_lerroak = new string[kont];

        for (int i = 0; i < kont; i++)
        {
            azken_lerroak[i] = lerroak_amaieran[i];
        }

        File.WriteAllLines(bidea, azken_lerroak);

        Console.WriteLine("Jokoa ezabatu da.");
    }
}
