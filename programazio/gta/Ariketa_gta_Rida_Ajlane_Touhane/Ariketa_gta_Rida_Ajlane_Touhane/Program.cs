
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

    Console.WriteLine("Aukeratu beste aukera bat: ");
    zbb = int.Parse(Console.ReadLine());
}

Console.WriteLine("Irten zara");


// 2. Joko baten bilduma-balioa kalkulatu
static void kalkulatubildumabalioa()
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
    DateTime data = DateTime.Parse(aldagaiak[1]);
    double balioa = double.Parse(aldagaiak[2].Replace("€", ""));

    double gehikuntza = 1.50;

    if (saga == true)
    {
        gehikuntza = 3.00;
    }

    int urteak = DateTime.Now.Year - data.Year;

    double balioa_berria = (urteak * gehikuntza) + balioa;

    Console.WriteLine($"Bildumaren gaurko balioa: {balioa_berria}€");
    Console.WriteLine($"Guztira hazi da: {balioa_berria - balioa}€");
}


// 3. Joko guztiak erakutsi
static void erakutzidatuak()
{
    string[] lerroak = File.ReadAllLines("jokoak.txt");

    Console.WriteLine("| Izenburua | Protagonista | Kodea | Saga nagusikoa? | Data | Balioa |");

    for (int i = 0; i < lerroak.Length; i++)
    {
        string[] zatiak = lerroak[i].Split('-');

        Console.WriteLine($"{zatiak[0]} | {zatiak[1]} | {zatiak[2]} | {zatiak[3]} | {zatiak[4]} | {zatiak[5]}");
    }
}


// 4. Kalkulatzeko behar diren datuak bilatu
static string[] itzulikokalkulatzekoaldagaiak(string kodea)
{
    string[] lerroak = File.ReadAllLines("jokoak.txt");

    for (int i = 0; i < lerroak.Length; i++)
    {
        string[] zatiak = lerroak[i].Split('-');

        if (zatiak[2] == kodea)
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


// 5. Joko berria gehitu
static void gehitujokoa()
{
    Console.WriteLine("Jokoaren izena:");
    string berria = Console.ReadLine();

    Console.WriteLine("Protagonistaren izena:");
    berria = berria + "-" + Console.ReadLine();

    Console.WriteLine("Jokoaren kodea:");
    berria = berria + "-" + Console.ReadLine();

    Console.WriteLine("Saga nagusikoa da? (true/false)");
    berria = berria + "-" + Console.ReadLine();

    Console.WriteLine("Argitaratze-data:");
    berria = berria + "-" + Console.ReadLine();

    Console.WriteLine("Oinarri-balioa:");
    berria = berria + "-" + Console.ReadLine();

    string[] lerroa = { berria };

    File.AppendAllLines("jokoak.txt", lerroa);

    Console.WriteLine("Jokoa gehitu da.");
}


// 6. Jokoa ezabatu
static void ezabatu()
{
    string[] lerroak_orig = File.ReadAllLines("jokoak.txt");

    Console.WriteLine("Aukeratu ezabatu nahi duzun jokoaren kodea:");
    string kodea = Console.ReadLine();

    int kont = 0;

    string[] lerroak_amaieran = new string[lerroak_orig.Length];

    for (int i = 0; i < lerroak_orig.Length; i++)
    {
        string[] zatiak = lerroak_orig[i].Split('-');

        if (zatiak[2] != kodea)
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

        File.WriteAllLines("jokoak.txt", azken_lerroak);

        Console.WriteLine("Jokoa ezabatu da.");
    }
}
