namespace Charakterguide
{
class Norecruit
{
    public int Age;
    public string Birthday; //?
    public string Height;

    public string Starterclass;

    public string Starterweapon; // kann vllt raus

    public string Clan; //muss evtll doch raus



        public Norecruit(int age, string birthday, string height, string starterclass, string starterweapon, string clan) // Constructor
        {
            Age = age;
            Birthday = birthday;
            Height = height;
            Starterclass = starterclass;
            Starterweapon = starterweapon;
            Clan = clan;
        }

        static void Main(string[] args)
    {
            // name auch noch? - alles außer starterclass nochmal überarbeiten
        Norecruit Peter = new Norecruit(16, "01.01", "163 cm", "Jäger", "Bogen", "Wind von Ribeira");

        Norecruit Tialla = new Norecruit(16, "02.02", "165 cm", "Kleriker", "Magie", "Wind von Ribeira"); 

        Norecruit Ultand = new Norecruit(23, "28.04", "170 cm", "Kleriker", "magie", "Tempel-Armee");

        Norecruit Bertrand = new Norecruit(28, "28.04", "180 cm", "Schwertkämpfer", "Schwert", "Bertrands Armee");

        Norecruit Gaitz = new Norecruit(23, "28.04", "170 cm", "Soldat", "Lanze", "Bertrands Armee");

        Norecruit Fabio = new Norecruit(25, "28.04", "190 cm", "Kleriker", "Magie", "Haus Lamine");

        Norecruit Orchel = new Norecruit(23, "28.04", "170 cm", "Kleriker", "Magie", "Linarias");

        Norecruit Bonaventure = new Norecruit(23, "28.04", "170 cm", "Kleriker", "Magie", "Megaira");

        Norecruit Tobias = new Norecruit(23, "28.04", "170 cm", "Soldat", "Axt", "Megaira");

        Norecruit Talimun = new Norecruit(23, "28.04", "180 cm", "Kleriker", "Magie", "Talimuns Recken");

        Norecruit Buccar = new Norecruit(23, "28.04", "170 cm", "Soldat", "Axt", "Rosen");

        Norecruit Anatolia = new Norecruit(23, "28.04", "170 cm", "Kleriker", "Magie", "Raben");

        Norecruit ShaLan = new Norecruit(23, "28.04", "170 cm", "Kleriker", "Magie", "Raben");

        Norecruit Centurio = new Norecruit(23, "28.04", "180 cm", "Bewehrter Ritter", "Axt", "Tempel-Armee");




            //kommt wieder weg
        Console.WriteLine(Peter.Age);
        Console.WriteLine(Tialla.Birthday);
        Console.WriteLine(Ultand.Height);
        Console.WriteLine(Bonaventure.Starterclass);
        Console.WriteLine(Talimun.Starterweapon);
        }
}
}