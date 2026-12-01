using System.Data;
using static System.Net.Mime.MediaTypeNames;

namespace sem_1_lab_09_rpg_character
{
    public class Player
    {
        public string name { get; }
        public string type { get; set; }
        public int level { get; set; }
        public int exp { get; set; }
        public int hp { get; set; }
        public int maxHp { get; }
        public int gold { get; set; }
        public int strengh { get; set; }
        public int armor { get; set; }
        public string otherChar { get; set; }

        public Player(string _name, int _maxHp)
        {
            this.name = _name;
            this.maxHp = _maxHp;
        }
        public int TakeDamage(int damage)
        {
            if (hp - damage <= 0 || damage < 0)
            {
                return -1;
            }
            hp -= damage;
            return (hp);
        }
        public int HealUp(int heal)
        {
            if (hp + heal > maxHp || heal < 0)
            {
                return -1;
            }
            hp += heal;
            return (hp);
        }
        public int GetExp(int exp)
        {
            if (exp < 0) 
            {
                return -1;
            } 
            this.exp += exp;
            return this.exp;
        }
        public int GetMoney(int gold)
        {
            if (gold < 0)
            {
                return -1;
            }
            this.gold += gold;
            return this.gold;
        }
        public int SpendMoney(int cost)
        {
            if (gold - cost < 0 || cost < 0)
            {
                return -1;
            }
            gold -= cost;
            return gold;
        }
        public int UpLevel(int newLevel) 
        { 
            if (newLevel < 0)
            {
                return -1;
            }
            level += newLevel;
            return level;
        }
    }


    public class Program
    {
        public static void Main(string[] args)
        {
            string[] lines = File.ReadAllLines("character.txt");
            bool flag = true;

            (string name, string type, int maxHp, int level, int exp, int hp, int gold, int armor) = GetData(lines[0]);

            Player p = new Player(name, maxHp);

            InitializePlayer(p, type, exp, hp, gold, armor, level);

            ShowInfo();
            string command = Console.ReadLine();
            flag = Panel(p, command);

            while (flag)
            {
                command = Console.ReadLine();
                flag = Panel(p, command);
            }
        }

        private static void InitializePlayer(Player pl, string type, int exp, int hp, int gold, int armor, int level)
        {
            pl.type = type;
            pl.exp = exp;
            pl.hp = hp;
            pl.gold = gold;
            pl.armor = armor;
            pl.level = level;
        }
        private static (string name, string type, int maxHp, int level, int exp, int hp, int gold, int armor) GetData(string line)
        {
            string[] s = line.Split("|");
            return (s[0], s[1], int.Parse(s[2]), int.Parse(s[3]), int.Parse(s[4]), int.Parse(s[5]), int.Parse(s[6]), int.Parse(s[7]));
        }

        private static void ShowInfo()
        {
            Console.WriteLine("| Выберите интересующую вас команду");
            Console.WriteLine("| 1 - Показать информацию о персонаже");
            Console.WriteLine("| 2 - Получить урон");
            Console.WriteLine("| 3 - Восстановить здоровье");
            Console.WriteLine("| 4 - Получить опыт");
            Console.WriteLine("| 5 - Получить золото");
            Console.WriteLine("| 6 - Потратить золото");
            Console.WriteLine("| 7 - Повысить уровень");
            Console.WriteLine("| 0 - Выход");
        }
        private static bool Panel(Player pl, string command)
        {
            bool correct = true;

            switch (command)
            {
                case "1":
                    ShowPlayerInfo(pl);
                    break;
                case "2":
                    Console.WriteLine("Введите количество урона");
                    if (pl.TakeDamage(int.Parse(Console.ReadLine())) == -1) 
                    {
                        Console.WriteLine("Введено неверное значение");
                        break;
                    }
                    Console.WriteLine($"Текущий уровень здоровья {pl.hp}");
                    break;
                case "3":
                    Console.WriteLine("Введите количство лечения");
                    if (pl.HealUp(int.Parse(Console.ReadLine())) == -1)
                    {
                        Console.WriteLine("Введено неверное значение");
                        break;
                    }
                    Console.WriteLine($"Текущий уровень здоровья {pl.hp}");
                    break;
                case "4":
                    Console.WriteLine("Введите количество опыта");
                    if (pl.GetExp(int.Parse(Console.ReadLine())) == -1)
                    {
                        Console.WriteLine("Введено неверное значение");
                        break;
                    }
                    Console.WriteLine($"Текущий уровень опыта {pl.exp}");
                    break;
                case "5":
                    Console.WriteLine("Введите количество золота");
                    if (pl.GetMoney(int.Parse(Console.ReadLine())) == -1)
                    {
                        Console.WriteLine("Введено неверное значение");
                        break;
                    }
                    Console.WriteLine($"Текущее количество золота {pl.gold}");
                    break;
                case "6":
                    Console.WriteLine("Введите количество золота");
                    if (pl.SpendMoney(int.Parse(Console.ReadLine())) == -1)
                    {
                        Console.WriteLine("Введено неверное значение");
                        break;
                    }
                    Console.WriteLine($"Текущее количество золота {pl.gold}");
                    break;
                case "7":
                    Console.WriteLine("Введите количество нового уровня");
                    if (pl.UpLevel(int.Parse(Console.ReadLine())) == -1)
                    {
                        Console.WriteLine("Введено неверное значение");
                        break;
                    }
                    Console.WriteLine($"Текущий уровень {pl.level}");
                    break;
                case "0":
                    return !correct;
                    break;
                default:
                    Console.WriteLine("Неизвестная команда");
                    break;
            }
            return correct;
        }
        private static int Check() 
        {
            return -1;
        }
        private static void ShowPlayerInfo(Player pl)
        {
            Console.WriteLine($"----Информация о Персонаже {pl.name}----");
            Console.WriteLine($"| Класс {pl.type}");
            Console.WriteLine($"| Количество текущего опыта {pl.exp}");
            Console.WriteLine($"| Текущее здоровье {pl.hp}");
            Console.WriteLine($"| Максимальное здоровье персонажа {pl.maxHp}");
            Console.WriteLine($"| Количество золота {pl.gold}");
            Console.WriteLine($"| Защита {pl.armor}");
            Console.WriteLine($"| Текущий уровень {pl.level}");


        }
    }
}

