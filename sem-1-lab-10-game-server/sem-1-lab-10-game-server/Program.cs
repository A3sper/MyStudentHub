using System.Data;
using System.Linq.Expressions;
using System.Numerics;
using System.Text;

namespace sem_1_lab_10_game_server
{
    public class Player
    {
        public string name { get; set; }
        public int level { get; set; }
        public int health { get; set; }
        public bool isOnline { get; set; }
        public Player Next;

        public Player(string _name, int _level, int _health, bool _isOnline) 
        {
            this.name = _name;
            this.level = _level ;
            this.health = _health;
            this.isOnline = _isOnline;
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            string[] lines = File.ReadAllLines("players.csv");
            List<Player> players = new List<Player>();
            Dictionary<string, Player> playersInDict = new Dictionary<string, Player>();
            bool flag = true;

            InitializePlayers(players, playersInDict, lines);

            ShowInfo();
            string command = Console.ReadLine();
            flag = Panel(players, playersInDict, command);

            while (flag)
            {
                command = Console.ReadLine();
                flag = Panel(players, playersInDict, command);
            }
        }
        

        private static void ShowInfo()
        {
            Console.WriteLine("1 - Подключить игрока");
            Console.WriteLine("2 - Отключить игрока");
            Console.WriteLine("3 - Показать всех игроков");
            Console.WriteLine("4 - Найти игрока");
            Console.WriteLine("5 - Изменить характеристики");
            Console.WriteLine("6 - Показать информацию");
            Console.WriteLine("0 - Выход");
        }

        private static bool Panel(List<Player> players, Dictionary<string, Player> playersInDict, string command)
        {
            bool correct = true;
            switch (command)
            {
                case "1":
                    AddNewPlayer(players, playersInDict, CreateNewPlayer());
                    break;
                case "2":
                    Console.WriteLine("Введите логин игрока");
                    RemovePlayer(players, playersInDict, FindPlayer(playersInDict, Console.ReadLine(), false));
                    break;
                case "3":
                    PrintPlayers(players);
                    break;
                case "4":
                    Console.WriteLine("Введите логин игрока");
                    FindPlayer(playersInDict, Console.ReadLine(), true);
                    break;
                case "5":
                    Console.WriteLine("Введите логин игрока");
                    ChangeChar(FindPlayer(playersInDict, Console.ReadLine(), false));
                    break;
                case "6":
                    ShowInfo();
                    break;
                case "0":
                    return !correct;
                default:
                    Console.WriteLine("Неизвестная команда");
                    break;
            }
            return correct;
        }

        private static Player CreateNewPlayer()
        {
            Console.WriteLine("Введите Логин");
            string login = Console.ReadLine();
            Console.WriteLine("Введите количество здоровья игрока");
            int health = int.Parse(Console.ReadLine());
            Console.WriteLine("Задайте уровень игрока");
            int level = int.Parse(Console.ReadLine());
            Console.WriteLine("Игрок сейчас в сети, напишите \"да\"\"нет\"");
            bool isOnline = Console.ReadLine() == "да";
            Console.WriteLine("Игрок успешно подключен!");
            return new Player(login, level, level, isOnline);
        }
        private static void AddNewPlayer(List<Player> players, Dictionary<string, Player> playersInDict, Player newPlayer)
        {
            players.Add(newPlayer);
            playersInDict.Add(newPlayer.name, newPlayer);
        }

        private static void RemovePlayer(List<Player> players, Dictionary<string, Player> playersInDict, Player pl) 
        {
            playersInDict.Remove(pl.name);
            players.Remove(pl);
            Console.WriteLine("Удаленино прошло успешно");
        }

        private static Player FindPlayer(Dictionary<string, Player> playersInDict, string login, bool needToPrint)
        {
            if (needToPrint)
            {
                PrintPlayer(playersInDict[login]);
            }
            return playersInDict[login];
        }


        private static void InitializePlayers(List<Player> players, Dictionary<string, Player> playersInDict, string[] lines)
        {
            string[] components;
            Player pl;
            Player cursor = null;
            for (int i = 0; i < lines.Length; i++)
            {
                components = lines[i].Split('|');
                pl = new Player(components[0], int.Parse(components[1]), int.Parse(components[2]), bool.Parse(components[3]));
                players.Add(pl);
                playersInDict.Add(pl.name, pl);
            }
        }

        private static void ChangeChar(Player pl)
        {
            Console.WriteLine("Выберите характеристику");
            Console.WriteLine("1 - Логин");
            Console.WriteLine("2 - Здоровье");
            Console.WriteLine("3 - Уровень");
            Console.WriteLine("4 - Онлайн/Оффлайн");
            string comand = Console.ReadLine();
            switch (comand)
            {
                case "1":
                    Console.WriteLine("Введите новое имя");
                    pl.name = Console.ReadLine();
                    break;
                case "2":
                    Console.WriteLine("Введите количество здоровья игрока");
                    pl.health = int.Parse(Console.ReadLine());
                    break;
                case "3":
                    Console.WriteLine("Задайте уровень игрока");
                    pl.level = int.Parse(Console.ReadLine());
                    break;
                case "4":
                    Console.WriteLine("Игрок сейчас в сети, напишите \"да\"\"нет\"");
                    pl.isOnline = Console.ReadLine() == "Да";
                    break;
                default:
                    Console.WriteLine("Неизвестная команда");
                    break;
            }
        }

        private static void PrintPlayers(List<Player> players)
        {
            foreach (Player player in players)
            {
                PrintPlayer(player);
            }
        }

        private static void PrintPlayer(Player pl)
        {
            Console.WriteLine($"Никнейм игрока: {pl.name}");
            Console.WriteLine($"Здоровье игрока: {pl.health}");
            Console.WriteLine($"Уровень игрока: {pl.level}");
            if (pl.isOnline)
            {
                Console.WriteLine("Игрок в сети");
            }
            else
            {
                Console.WriteLine("Игрок не в сети");
            }
        }

    }
}
