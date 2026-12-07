using Microsoft.VisualStudio.TestPlatform.TestHost;
using NUnit.Framework;
using sem_1_lab_11_inventory_stacks;
using System;
using System.Collections.Generic;
using System.IO;
using Program = sem_1_lab_11_inventory_stacks.Program;
namespace sem_1_lab_11_tests
{
    [TestFixture]
    [NonParallelizable]
    public class ExampleTests
    {
        private List<Item> inventory = null!;

        [SetUp]
        public void Setup()
        {
            inventory = new List<Item>
            {
                new Item("Stone", 25),
                new Item("Stone", 40),
                new Item("Torch", 100),
                new Item("Wood", 120)
            };
        }

        // Проверка конструктора

        [Test]
        public void Constructor_CorrectValues()
        {
            Item item = new Item("Stone", 25);

            Assert.That(item.Type, Is.EqualTo("Stone"));
            Assert.That(item.Number, Is.EqualTo(25));
        }

        // Проверка перегруженных операторов

        [Test]
        public void Operator_Addition()
        {
            Item result = inventory[0] + inventory[1];

            Assert.That(result.Type, Is.EqualTo("Stone"));
            Assert.That(result.Number, Is.EqualTo(65));
        }

        [Test]
        public void Operator_Subtraction()
        {
            Item result = inventory[1] - inventory[0];

            Assert.That(result.Type, Is.EqualTo("Stone"));
            Assert.That(result.Number, Is.EqualTo(15));
        }

        [Test]
        public void Operator_Equal()
        {
            Assert.That(inventory[0] == inventory[1], Is.True);
        }

        [Test]
        public void Operator_NotEqual()
        {
            Assert.That(inventory[0] != inventory[2], Is.True);
        }

        [Test]
        public void Operator_Equal_IgnoreCase()
        {
            Item a = new Item("Stone", 25);
            Item b = new Item("stone", 25);

            Assert.That(a == b, Is.True);
        }

        [Test]
        public void Operator_Greater()
        {
            Assert.That(inventory[1] > inventory[0], Is.True);
        }

        [Test]
        public void Operator_Less()
        {
            Assert.That(inventory[0] < inventory[1], Is.True);
        }

        // Проверка ToString

        [Test]
        public void ToString_CorrectFormat()
        {
            Assert.That(
                inventory[0].ToString(),
                Is.EqualTo("Предмет Stone - 25 шт.")
            );
        }

        // Загрузка предметов

        [Test]
        public void InitializeItems_CorrectData()
        {
            List<Item> items = new List<Item>();

            string[] file =
            {
                "Stone|25",
                "Torch|40",
                "Wood|120"
            };

            Program.InitializeItems(items, file);

            Assert.That(items.Count, Is.EqualTo(3));
            Assert.That(items[0].Type, Is.EqualTo("Stone"));
            Assert.That(items[0].Number, Is.EqualTo(25));
            Assert.That(items[1].Number, Is.EqualTo(40));
            Assert.That(items[2].Number, Is.EqualTo(120));
        }

        // Создание новой стопки

        [Test]
        public void CreateNewStack_ValidNumber()
        {
            TextReader originalInput = Console.In;

            try
            {
                Console.SetIn(new StringReader("Iron\n50\n"));

                Program.CreateNewStack(inventory);

                Assert.That(inventory.Count, Is.EqualTo(5));
                Assert.That(inventory[4].Type, Is.EqualTo("Iron"));
                Assert.That(inventory[4].Number, Is.EqualTo(50));
            }
            finally
            {
                Console.SetIn(originalInput);
            }
        }

        [TestCase(0)]
        [TestCase(-10)]
        public void CreateNewStack_InvalidNumber(int number)
        {
            TextReader originalInput = Console.In;

            try
            {
                Console.SetIn(
                    new StringReader($"Iron\n{number}\n")
                );

                Program.CreateNewStack(inventory);

                Assert.That(inventory.Count, Is.EqualTo(4));
            }
            finally
            {
                Console.SetIn(originalInput);
            }
        }

        // Объединение стопок

        [TestCase(0, 1)]
        [TestCase(1, 0)]
        public void MergeStacks_SameType(int first, int second)
        {
            Program.MergeStacks(inventory, first, second);

            Assert.That(inventory.Count, Is.EqualTo(3));

            Item result = inventory[2];

            Assert.That(result.Type, Is.EqualTo("Stone"));
            Assert.That(result.Number, Is.EqualTo(65));
        }

        [Test]
        public void MergeStacks_DifferentTypes()
        {
            Program.MergeStacks(inventory, 0, 2);

            Assert.That(inventory.Count, Is.EqualTo(4));
            Assert.That(inventory[0].Number, Is.EqualTo(25));
            Assert.That(inventory[2].Number, Is.EqualTo(100));
        }

        [Test]
        public void MergeStacks_InvalidIndex()
        {
            Program.MergeStacks(inventory, 0, 10);

            Assert.That(inventory.Count, Is.EqualTo(4));
        }

        // Разделение стопок

        [Test]
        public void DivideStacks_EqualParts()
        {
            Program.DivideStacks(inventory, 2, 4);

            Assert.That(inventory.Count, Is.EqualTo(7));

            for (int i = 3; i < inventory.Count; i++)
            {
                Assert.That(inventory[i].Type, Is.EqualTo("Torch"));
                Assert.That(inventory[i].Number, Is.EqualTo(25));
            }
        }

        [Test]
        public void DivideStacks_WithRemainder()
        {
            List<Item> items = new List<Item>
            {
                new Item("Stone", 10)
            };

            Program.DivideStacks(items, 0, 3);

            Assert.That(items.Count, Is.EqualTo(3));
            Assert.That(items[0].Number, Is.EqualTo(4));
            Assert.That(items[1].Number, Is.EqualTo(3));
            Assert.That(items[2].Number, Is.EqualTo(3));
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(26)]
        public void DivideStacks_InvalidDivider(int divider)
        {
            Program.DivideStacks(inventory, 0, divider);

            Assert.That(inventory.Count, Is.EqualTo(4));
            Assert.That(inventory[0].Number, Is.EqualTo(25));
        }

        [Test]
        public void DivideStacks_InvalidIndex()
        {
            Program.DivideStacks(inventory, 10, 2);

            Assert.That(inventory.Count, Is.EqualTo(4));
        }

        // Сравнение стопок

        [TestCase(0, 1, "Первая стопка меньше второй.")]
        [TestCase(1, 0, "Первая стопка больше второй.")]
        [TestCase(0, 0, "Стопки равны.")]
        [TestCase(0, 2, "Тип предметов отличается.")]
        [TestCase(0, 10, "Такого id нет в списке!")]
        public void CompareStacks_CorrectResult(
            int first, int second, string expected)
        {
            TextWriter originalOutput = Console.Out;
            using StringWriter output = new StringWriter();

            try
            {
                Console.SetOut(output);

                Program.CompareStacks(inventory, first, second);

                Assert.That(
                    output.ToString(),
                    Does.Contain(expected)
                );
            }
            finally
            {
                Console.SetOut(originalOutput);
            }
        }

        // Вывод инвентаря

        [Test]
        public void PrintInventory_CorrectOutput()
        {
            TextWriter originalOutput = Console.Out;
            using StringWriter output = new StringWriter();

            try
            {
                Console.SetOut(output);

                Program.PrintInventory(inventory);

                string result = output.ToString();

                Assert.That(result,
                    Does.Contain("id0 Предмет Stone - 25 шт."));

                Assert.That(result,
                    Does.Contain("id1 Предмет Stone - 40 шт."));

                Assert.That(result,
                    Does.Contain("id2 Предмет Torch - 100 шт."));

                Assert.That(result,
                    Does.Contain("id3 Предмет Wood - 120 шт."));
            }
            finally
            {
                Console.SetOut(originalOutput);
            }
        }

        // Проверка меню

        [Test]
        public void Panel_Exit()
        {
            Assert.That(Program.Panel(inventory, "0"), Is.False);
        }

        [Test]
        public void Panel_UnknownCommand()
        {
            Assert.That(Program.Panel(inventory, "999"), Is.True);
        }
    }
}