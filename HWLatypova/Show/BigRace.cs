using HWLatypova.Game;
namespace HWLatypova.Show
{
    internal class BigRace
    {
        private List<GameTemplate> _gameList;
        public GameTemplate Game { set { _gameList.Add(value); } }
        private List<Team.Team> _teams;
        public Team.Team Team { set { _teams.Add(value); } }
        public BigRace()
        {
            _gameList = new List<GameTemplate>();
            _teams = new List<Team.Team>();
        }
        public void Start ()
        {
            Console.WriteLine("\nбольшая гонка началась");
            foreach (var game in _gameList)
            {
                Console.WriteLine($"ДА НАЧНЕТСЯ ЖЕ {game.Name}");
                game.StartGame();
                Console.WriteLine('\n');
            }
            Console.WriteLine("большая гонка завершилась, победила дружба");
        }
    }
}
