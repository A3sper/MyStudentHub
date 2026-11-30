using System;
using System.Reflection;
using NUnit.Framework;
using sem_1_lab_08_map_editor;

namespace sem_1_lab_08_tests
{
    [TestFixture]
    public class ExampleTests
    {
        private Map map;
        private Map backup;

        [SetUp]
        public void Setup()
        {
            map = new Map();
            backup = new Map();

            string[] lines =
            {
                "10|6",
                "##########",
                "#........#",
                "#..W.....#",
                "#....P...#",
                "#........#",
                "##########"
            };

            Invoke("InitializeMap", lines, map);
        }

        private static object? Invoke(string name, params object[] args)
        {
            return typeof(Program)
                .GetMethod(name, BindingFlags.NonPublic |
                                 BindingFlags.Static)!
                .Invoke(null, args);
        }

        [Test]
        public void InitializeMap_CorrectSize()
        {
            Assert.That(map.width, Is.EqualTo(10));
            Assert.That(map.height, Is.EqualTo(6));
            Assert.That(map.cells.GetLength(0), Is.EqualTo(6));
            Assert.That(map.cells.GetLength(1), Is.EqualTo(10));
        }

        [Test]
        public void InitializeMap_CorrectCells()
        {
            Assert.That(map.cells[0, 0].c, Is.EqualTo('#'));
            Assert.That(map.cells[1, 1].c, Is.EqualTo('.'));
            Assert.That(map.cells[2, 3].c, Is.EqualTo('W'));
            Assert.That(map.cells[3, 5].c, Is.EqualTo('P'));
        }

        [TestCase('.')]
        [TestCase('#')]
        [TestCase('~')]
        [TestCase('^')]
        public void ChangeCell_CorrectType(char symbol)
        {
            var result = Invoke("ChangeCell", 2, 1, symbol, map);

            Assert.That(result, Is.True);
            Assert.That(map.cells[1, 2].c, Is.EqualTo(symbol));
        }

        [Test]
        public void FindCell_PlayerPosition()
        {
            var result = Invoke("FindCell", map, 'P');

            Assert.That(result, Is.EqualTo((5, 3)));
        }

        [Test]
        public void MovePlayer_CorrectPosition()
        {
            var result = Invoke("MovePlayer", 2, 4, map);

            Assert.That(result, Is.True);
            Assert.That(map.cells[4, 2].c, Is.EqualTo('P'));
            Assert.That(map.cells[3, 5].c, Is.EqualTo('.'));
        }

        [Test]
        public void MovePlayer_CannotMoveIntoWall()
        {
            Invoke("MovePlayer", 0, 0, map);

            Assert.That(map.cells[0, 0].c, Is.EqualTo('#'));
            Assert.That(map.cells[3, 5].c, Is.EqualTo('P'));
        }

        [Test]
        public void MakeCopy_CorrectSize()
        {
            Invoke("MakeCopy", map, backup);

            Assert.That(backup.width, Is.EqualTo(map.width));
            Assert.That(backup.height, Is.EqualTo(map.height));
        }

        [Test]
        public void MakeCopy_IndependentArray()
        {
            Invoke("MakeCopy", map, backup);

            Assert.That(backup.cells, Is.Not.SameAs(map.cells));

            Invoke("ChangeCell", 1, 1, '^', map);

            Assert.That(map.cells[1, 1].c, Is.EqualTo('^'));
            Assert.That(backup.cells[1, 1].c, Is.EqualTo('.'));
        }

        [Test]
        public void Backup_RestoresCells()
        {
            Invoke("MakeCopy", map, backup);

            Invoke("ChangeCell", 1, 1, '^', map);
            Invoke("ChangeCell", 2, 2, '~', map);

            Invoke("Backup", backup, map);

            Assert.That(map.cells[1, 1].c, Is.EqualTo('.'));
            Assert.That(map.cells[2, 2].c, Is.EqualTo('.'));
        }

        [Test]
        public void Backup_RestoresPlayer()
        {
            Invoke("MakeCopy", map, backup);

            Invoke("MovePlayer", 2, 4, map);
            Invoke("Backup", backup, map);

            Assert.That(map.cells[3, 5].c, Is.EqualTo('P'));
            Assert.That(map.cells[4, 2].c, Is.EqualTo('.'));
        }

        [Test]
        public void Backup_RestoresEntireMap()
        {
            Invoke("MakeCopy", map, backup);

            Invoke("ChangeCell", 1, 1, '^', map);
            Invoke("ChangeCell", 2, 2, '#', map);
            Invoke("MovePlayer", 2, 4, map);

            Invoke("Backup", backup, map);

            for (int i = 0; i < map.height; i++)
            {
                for (int j = 0; j < map.width; j++)
                {
                    Assert.That(
                        map.cells[i, j].c,
                        Is.EqualTo(backup.cells[i, j].c)
                    );
                }
            }
        }
    }
}