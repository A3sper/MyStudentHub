using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using sem_1_lab_10_game_server;

namespace sem_1_lab_10_tests
{
    [TestFixture]
    [NonParallelizable]
    public class ExampleTests
    {
        private List<Player> players = null!;
        private Dictionary<string, Player> playersInDict = null!;

        [SetUp]
        public void Setup()
        {
            players = new List<Player>();
            playersInDict = new Dictionary<string, Player>();

            string[] lines =
            {
                "NorthernFox|18|100|true",
                "PixelMage|12|75|true",
                "StoneWolf|9|0|false",
                "RiverPilot|21|100|true",
                "OldMiner|4|30|false"
            };

            Invoke("InitializePlayers",
                players, playersInDict, lines);
        }

        private static object? Invoke(
            string name, params object[] args)
        {
            return typeof(Program)
                .GetMethod(name, BindingFlags.NonPublic |
                                 BindingFlags.Static)!
                .Invoke(null, args);
        }

        // Проверка конструктора

        [Test]
        public void Player_Constructor()
        {
            Player p = new Player("TestPlayer", 10, 80, true);

            Assert.That(p.name, Is.EqualTo("TestPlayer"));
            Assert.That(p.level, Is.EqualTo(10));
            Assert.That(p.health, Is.EqualTo(80));
            Assert.That(p.isOnline, Is.True);
        }

        // Проверка загрузки игроков

        [Test]
        public void InitializePlayers_CorrectCount()
        {
            Assert.That(players.Count, Is.EqualTo(5));
            Assert.That(playersInDict.Count, Is.EqualTo(5));
        }

        [Test]
        public void InitializePlayers_CorrectData()
        {
            Player p = playersInDict["NorthernFox"];

            Assert.That(p.name, Is.EqualTo("NorthernFox"));
            Assert.That(p.level, Is.EqualTo(18));
            Assert.That(p.health, Is.EqualTo(100));
            Assert.That(p.isOnline, Is.True);
        }

        [Test]
        public void InitializePlayers_SameObjects()
        {
            Assert.That(
                players[0],
                Is.SameAs(playersInDict["NorthernFox"])
            );
        }

        // Проверка добавления игрока в список

        [Test]
        public void AddNewPlayer_AddedToList()
        {
            Player p = new Player("NewPlayer", 1, 100, true);

            Invoke("AddNewPlayer", players, playersInDict, p);

            Assert.That(players.Count, Is.EqualTo(6));
            Assert.That(players.Contains(p), Is.True);
        }

        // Проверка удаления игрока

        [Test]
        public void RemovePlayer_RemovedFromCollections()
        {
            Player p = playersInDict["NorthernFox"];

            Invoke("RemovePlayer", players, playersInDict, p);

            Assert.That(players.Count, Is.EqualTo(4));
            Assert.That(playersInDict.Count, Is.EqualTo(4));
            Assert.That(players.Contains(p), Is.False);
            Assert.That(
                playersInDict.ContainsKey("NorthernFox"),
                Is.False
            );
        }

        // Проверка поиска игрока

        [Test]
        public void FindPlayer_CorrectPlayer()
        {
            var result = Invoke(
                "FindPlayer", playersInDict, "PixelMage", false
            );

            Assert.That(
                result,
                Is.SameAs(playersInDict["PixelMage"])
            );
        }

        // Проверка ссылочных типов

        [Test]
        public void Player_ChangesInBothCollections()
        {
            players[0].health = 50;

            Assert.That(
                playersInDict["NorthernFox"].health,
                Is.EqualTo(50)
            );
        }

        // Проверка изменения здоровья

        [Test]
        public void ChangeChar_ChangeHealth()
        {
            Player p = playersInDict["NorthernFox"];

            TextReader originalInput = Console.In;

            try
            {
                Console.SetIn(new StringReader("2\n50\n"));

                Invoke("ChangeChar", p);

                Assert.That(p.health, Is.EqualTo(50));
            }
            finally
            {
                Console.SetIn(originalInput);
            }
        }

        // Проверка изменения уровня

        [Test]
        public void ChangeChar_ChangeLevel()
        {
            Player p = playersInDict["NorthernFox"];

            TextReader originalInput = Console.In;

            try
            {
                Console.SetIn(new StringReader("3\n25\n"));

                Invoke("ChangeChar", p);

                Assert.That(p.level, Is.EqualTo(25));
            }
            finally
            {
                Console.SetIn(originalInput);
            }
        }

        // Проверка изменения статуса игрока

        [TestCase("Да", true)]
        [TestCase("Нет", false)]
        public void ChangeChar_ChangeOnline(
            string answer, bool expected)
        {
            Player p = playersInDict["NorthernFox"];

            TextReader originalInput = Console.In;

            try
            {
                Console.SetIn(
                    new StringReader($"4\n{answer}\n")
                );

                Invoke("ChangeChar", p);

                Assert.That(p.isOnline, Is.EqualTo(expected));
            }
            finally
            {
                Console.SetIn(originalInput);
            }
        }

        // Проверка вывода информации об игроке

        [Test]
        public void PrintPlayer_CorrectInformation()
        {
            TextWriter originalOutput = Console.Out;
            using StringWriter output = new StringWriter();

            try
            {
                Console.SetOut(output);

                Invoke("PrintPlayer", players[0]);

                string result = output.ToString();

                Assert.That(result, Does.Contain("NorthernFox"));
                Assert.That(result, Does.Contain("100"));
                Assert.That(result, Does.Contain("18"));
                Assert.That(result, Does.Contain("Игрок в сети"));
            }
            finally
            {
                Console.SetOut(originalOutput);
            }
        }

        // Проверка вывода всех игроков

        [Test]
        public void PrintPlayers_AllPlayers()
        {
            TextWriter originalOutput = Console.Out;
            using StringWriter output = new StringWriter();

            try
            {
                Console.SetOut(output);

                Invoke("PrintPlayers", players);

                string result = output.ToString();

                foreach (Player p in players)
                {
                    Assert.That(result, Does.Contain(p.name));
                }
            }
            finally
            {
                Console.SetOut(originalOutput);
            }
        }

        // Проверка выхода из программы

        [Test]
        public void Panel_Exit()
        {
            var result = Invoke(
                "Panel", players, playersInDict, "0"
            );

            Assert.That(result, Is.False);
        }

        // Проверка неизвестной команды

        [Test]
        public void Panel_UnknownCommand()
        {
            var result = Invoke(
                "Panel", players, playersInDict, "999"
            );

            Assert.That(result, Is.True);
        }
    }
}