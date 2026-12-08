namespace Charakterguide
{
    class Recruit
    {
        public int Age;
        public string Birthday; //?
        public string Height;

        public string Starterclass;

        public string Starterweapon; // kann vllt raus

        public string Clan; //muss evtll doch raus



        public Recruit(int age, string birthday, string height, string starterclass, string starterweapon, string clan) // Constructor
        {
            Age = age; // Problem beim Alter: manche haben kein genanntes Alter
            Birthday = birthday;
            Height = height;
            Starterclass = starterclass;
            Starterweapon = starterweapon;
            Clan = clan;
        }

        static void Main(string[] args)
        {
            // name auch noch? - alles außer starterclass nochmal überarbeiten
            Recruit Jester = new Recruit(20, "01.01", "170 cm", "Gladiator", "Schwert", "Bertrands Armee");

            Recruit Goliath = new Recruit(20, "01.01", "170 cm", "Soldat", "Axt", "Bertrands Armee");

            Recruit Dante = new Recruit(20, "01.01", "170 cm", "Kleriker", "Magie", "Bertrands Armee");

            Recruit Esmeralda = new Recruit(20, "01.01", "170 cm", "Soldat", "Lanze", "Haus Lamine");

            Recruit Mikaela = new Recruit(20, "01.01", "170 cm", "Gladiator", "Axt", "Haus Lamine");

            Recruit Diego = new Recruit(20, "01.01", "170 cm", "Jäger", "Schwert", "Liinarias");

            Recruit Loretta = new Recruit(14, "01.01", "140 cm", "Gladiator", "Schwert", "Linarias");

            Recruit Seteth = new Recruit(20, "01.01", "170 cm", "Kleriker", "Magie", "Linarias");

            Recruit Ninae = new Recruit(20, "01.01", "170 cm", "Soldat", "Lanze", "Linarias");

            Recruit Lilian = new Recruit(20, "01.01", "170 cm", "Jäger", "Bogen", "Megaira");

            Recruit Lysander = new Recruit(20, "01.01", "170 cm", "Orniusritter", "Lanze", "Megaira");

            Recruit Ursula = new Recruit(20, "01.01", "170 cm", "Jäger", "Bogen", "Talimuns Recken");



            //kommt wieder weg
            Console.WriteLine(Jester.Age);
            Console.WriteLine(Goliath.Birthday);
        }
    }
}