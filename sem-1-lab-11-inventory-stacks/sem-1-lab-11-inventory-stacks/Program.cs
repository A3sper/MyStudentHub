namespace sem_1_lab_11_inventory_stacks
{
    public class Item
    {
        public string Type { get; }
        public int Number { get; set; }

        public static Item operator +(Item a, Item b)
        {
            return new Item(a.Type, a.Number + b.Number);
        }
        public static Item operator -(Item a, Item b)
        {
            return new Item(a.Type, a.Number - b.Number);
        }
        public static bool operator ==(Item a, Item b)
        {
            return a.Type.ToLower() == b.Type.ToLower();
        }
        public static bool operator !=(Item a, Item b)
        {
            return a.Type.ToLower() != b.Type.ToLower();
        }
        public static bool operator >(Item a, Item b)
        {
            return a.Number > b.Number;
        }
        public static bool operator <(Item a, Item b)
        {
            return a.Number < b.Number;
        }

        public override string ToString()
        {
            return $"Предмет {Type} - {Number} шт.";
        }

        public Item(string type, int number)
        {
            this.Type = type;
            this.Number = number;
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            string[] file = File.ReadAllLines("stacks.txt");
            List<Item> inventory = new List<Item>();
            InitializeItems(inventory, file);
            ShowInfo();

            bool flag = true;
            string command;
            while (flag)
            {
                command = Console.ReadLine();
                flag = Panel(inventory, command);
            }
        }

        public static void ShowInfo()
        {
            Console.WriteLine("1 - Создать стопку");
            Console.WriteLine("2 - Объединить стопки");
            Console.WriteLine("3 - Разделить стопку");
            Console.WriteLine("4 - Сравнить стопки");
            Console.WriteLine("5 - Показать все стопки");
            Console.WriteLine("0 - Выход");
        }

        public static bool Panel(List<Item> inventory, string command)
        {
            switch (command)
            {
                case "1":
                    CreateNewStack(inventory);
                    PrintInventory(inventory);
                    break;
                case "2":
                    Console.WriteLine("Введите id первого предмета, затем id второго предмета.");
                    MergeStacks(inventory, int.Parse(Console.ReadLine()), int.Parse(Console.ReadLine()));
                    PrintInventory(inventory);
                    break;
                case "3":
                    Console.WriteLine("Введите id предмета, затем количество стопок для разложения.");
                    DivideStacks(inventory, int.Parse(Console.ReadLine()), int.Parse(Console.ReadLine()));
                    PrintInventory(inventory);
                    break;
                case "4":
                    Console.WriteLine("Введите id первого предмета, затем id второго предмета.");
                    CompareStacks(inventory, int.Parse(Console.ReadLine()), int.Parse(Console.ReadLine()));
                    PrintInventory(inventory);
                    break;
                case "5":
                    PrintInventory(inventory);
                    break;
                case "0":
                    return false;
                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
            return true;
        }

        public static void InitializeItems(List<Item> inventory, string[] file)
        {
            string type;
            int number;

            foreach (string item in file) 
            {
                (type, number) = (item.Split('|')[0], int.Parse(item.Split('|')[1]));
                inventory.Add(new Item(type, number));
            }
        }
        public static void CreateNewStack(List<Item> inventory)
        {
            Console.WriteLine("Введите тип предмета");
            string type = Console.ReadLine();
            Console.WriteLine("Введите количество в стопке");
            int number = int.Parse(Console.ReadLine());
            if (number > 0)
            {
                inventory.Add(new Item(type, number));
            }
            else
            {
                Console.WriteLine("Вы ввели 0 или отрицательное число.");
            }
        }

        public static void DivideStacks(List<Item> inventory, int id, int divider)
        {   if (id >= inventory.Count || id < 0)
            {
                Console.WriteLine("Такого айди нет в списке!");
                return;
            }
            else if(inventory[id].Number < divider || divider <= 0) 
            {
                Console.WriteLine("Вы пытаетесь разложить на слишком большое кол-во стопок или разделить на 0 и менее!");
                return;
            }
            string type = inventory[id].Type;
            int stack = inventory[id].Number;
            int counter;

            for (int i = 0; i < divider; i++)
            {
                if (stack % divider != 0 && i == 0)
                {
                    counter = (int)Math.Floor((double)stack / divider) + stack % divider;
                    inventory.Add(new Item(type, counter));
                }
                else
                {
                    counter = (int)Math.Floor((double)stack / divider);
                    inventory.Add(new Item(type, counter));
                }
            }
            inventory.RemoveAt(id);
        }

        public static void PrintInventory(List<Item> inventory)
        {
            Console.WriteLine("---------------Инвентарь---------------");
            int c = 0;
            foreach (Item item in inventory) 
            {
                Console.WriteLine($"id{c} {item}");
                c++;
            }
        }

        public static void MergeStacks(List<Item> inventory, int id_1, int id_2)
        {
            if (id_1 < inventory.Count && id_2 < inventory.Count && id_1 != id_2 && id_1 >= 0 && id_2 >= 0) {
                if (inventory[id_1] == inventory[id_2])
                {
                    inventory.Add(inventory[id_1] + inventory[id_2]);
                    if (id_1 > id_2)
                    {
                        inventory.RemoveAt(id_1);
                        inventory.RemoveAt(id_2);
                    }
                    else
                    {
                        inventory.RemoveAt(id_2);
                        inventory.RemoveAt(id_1);
                    }
                    Console.WriteLine("Стопки успешно соединены!");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Такого id нет в списке!");
                return;
            }
            Console.WriteLine("Вы пытаетесь сложить стопки с разными типами предметов!");
        }

        public static void CompareStacks(List<Item> inventory, int id_1, int id_2) 
        {
            if (id_1 < inventory.Count && id_2 < inventory.Count && id_1 >= 0 && id_2 >= 0)
            {
                if (inventory[id_1] == inventory[id_2] && (id_1 < inventory.Count && id_2 < inventory.Count))
                {
                    if (inventory[id_1] > inventory[id_2])
                    {
                        Console.WriteLine("Первая стопка больше второй.");
                    }
                    else if (inventory[id_1] < inventory[id_2])
                    {
                        Console.WriteLine("Первая стопка меньше второй.");
                    }
                    else
                    {
                        Console.WriteLine("Стопки равны.");
                    }
                    return;
                }
            }
            else
            {
                Console.WriteLine("Такого id нет в списке!");
                return;
            }
            Console.WriteLine("Тип предметов отличается.");
        }
        
    }
}
