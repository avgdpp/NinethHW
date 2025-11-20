using HWLatypova.Game;
using HWLatypova.Show;
using HWLatypova.Team;

namespace HomeWork
{
    class Program
    {
        public static void Main()
        {
            BigRace bigRace = new BigRace();
            Country country;
            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine("введите название страын");
                if (Country.TryParse(Console.ReadLine(), out country))
                {
                    bigRace.Team = new Team(15, country);
                }
                else
                {
                    throw new Exception("введеной вами страны нет на шоу");
                }
            }
            bigRace.Game = new Fishing();
            bigRace.Game = new Postmans();
            bigRace.Game = new Mousetrap();
            bigRace.Game = new Slide();
            bigRace.Game = new Beach();
            bigRace.Game = new Sea();
            bigRace.Game = new SecretGame();
            bigRace.Start();
        }
    }
}