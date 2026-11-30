using System.ComponentModel;
using System.Runtime.InteropServices;

namespace sem_1_lab_08_map_editor
{
    public class Map
    {
        public Player pl { get; set; }
        public Cell[,] cells { get; set; }
        public int width { get; set; }
        public int height { get; set; }
    }
    public struct Position
    {
        public int X { get; set; }
        public int Y { get; set; }
    }
    public struct Cell
    {
        public char c { get; set; }
    }
    public struct Player
    {
        public Position pos { get; set; }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            string[] lines = File.ReadAllLines("map.txt");
            Map map = new Map();
            Map newBackup = new Map();
            bool test = true;

            InitializeMap(lines, map);

            PrintInfo();
            string command = Console.ReadLine();
            test = Conditions(command, map, newBackup);

            while (test)
            {
                command = Console.ReadLine();
                test = Conditions(command, map, newBackup);

            }

        }
        
        private static void PrintInfo()
        {
            Console.WriteLine("Введите нужную команду");
            Console.WriteLine("1 - Показать карту");
            Console.WriteLine("2 - Изменить клетку");
            Console.WriteLine("3 - Переместить игрока");
            Console.WriteLine("4 - Создать снимок карты");
            Console.WriteLine("5 - Восстановить снимок");
            Console.WriteLine("0 - Выход");
        }

        private static bool Conditions(string command, Map map, Map newBackup)
        {
            bool correct = true;
            int X, Y;
            switch (command)
            {
                case "1":
                    ShowMap(map);
                    break;
                case "2":
                    ChooseCell(map);
                    ShowMap(map);
                    break;
                case "3":
                    Console.WriteLine("Введите новую координату игрока, сначала X, затем Y");
                    X = int.Parse(Console.ReadLine());
                    Y = int.Parse(Console.ReadLine());
                    MovePlayer(X, Y, map);
                    ShowMap(map);
                    break;
                case "4":
                    MakeCopy(map, newBackup);
                    Console.WriteLine("Успешно скопировано!");
                    break;
                case "5":
                    Backup(newBackup, map);
                    Console.WriteLine("Бэкап!");
                    ShowMap(map);
                    break;
                case "0": 
                    return !correct;
                default: 
                    Console.WriteLine("Неверная команда");
                    break;

            }

            return correct;
        }

        private static void ChooseCell(Map map)
        {
            int X, Y;
            string choose;

            Console.WriteLine("Введите координату X:");
            X = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите координату Y:");
            Y = int.Parse(Console.ReadLine());

            Console.WriteLine("Выберите новый тип клетки:");
            Console.WriteLine("1 - Земля");
            Console.WriteLine("2 - Стена");
            Console.WriteLine("3 - Вода");
            Console.WriteLine("4 - Лава");
            
            choose = Console.ReadLine();
            switch (choose)
            {
                case "1":
                    ChangeCell(X, Y, '.', map);
                    break;
                case "2":
                    ChangeCell(X, Y, '#', map);
                    break;
                case "3":
                    ChangeCell(X, Y, '~', map);
                    break;
                case "4":
                    ChangeCell(X, Y, '^', map);
                    break;
                default:
                    Console.WriteLine("Неизвестный тип блока. Выберите из списка.");
                    break;
            }

        }
        private static void ShowMap(Map map)
        {
            for (int i = 0; i < map.height; i++)
            {
                for (int j = 0; j < map.width; j++)
                {
                    Console.Write(map.cells[i,j].c);
                }
                Console.WriteLine();
            }
        }

        private static void InitializeMap(string[] lines, Map map)
        {
            map.width = int.Parse(lines[0].Split('|')[0]);
            map.height = int.Parse(lines[0].Split('|')[1]);
            map.cells = new Cell[map.height, map.width];

            for (int i = 1; i < lines.Length; i++)
            {
                for (int j = 0; j < lines[i].Length; j++)
                {
                    map.cells[i-1, j].c = lines[i][j];
                }
            }
        }
        private static bool ChangeCell(int x, int y, char c, Map map)
        {
            bool correct = true;
            if (x <= map.width && y <= map.height)
            {
                map.cells[y, x].c = c;
            }
            else
            {
                return !correct;
            }
            return correct;
        }

        private static bool MovePlayer(int x, int y, Map map)
        {
            bool correct = true;
            int X_p, Y_p;
            if (x < map.width && y < map.height)
            {
                if (map.cells[y,x].c != '#')
                {
                    (X_p, Y_p) = FindCell(map, 'P');
                    ChangeCell(X_p, Y_p, '.', map);
                    ChangeCell(x, y, 'P', map);
                }
                else
                {
                    Console.WriteLine("Стена!");
                }
                          
            }
            else
            {
                return !correct;
            }
            return correct;
        }

        private static (int x_found, int y_found) FindCell(Map map, char c)
        {
            for (int i = 0; i < map.height; i++)
            {
                for (int j = 0; j < map.width; j++)
                {
                    if (map.cells[i, j].c == c)
                    {
                        return (j, i);
                    }
                }
            }
            return (0, 0);
        }

        private static void MakeCopy(Map map, Map newBackup) 
        {
            newBackup.width = map.width;
            newBackup.height = map.height;
            newBackup.cells = new Cell[map.height, map.width];
            for (int i = 0; i < newBackup.height; i++)
            {
                for (int j = 0; j < newBackup.width; j++)
                {
                    newBackup.cells[i, j].c = map.cells[i,j].c;
                }
            }
        }

        private static void Backup(Map backup, Map map)
        {
            
            for (int i = 0; i < backup.height; i++)
            {
                for (int j = 0; j < backup.width; j++)
                {
                    map.cells[i, j].c = backup.cells[i, j].c;
                }
            }
        }
    }
}
