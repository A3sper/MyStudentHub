using NUnit.Framework;
using sem_1_lab_09_rpg_character;

namespace sem_1_lab_09_tests
{
    [TestFixture]
    public class ExampleTests
    {
        private Player player = null!;

        [SetUp]
        public void Setup()
        {
            player = new Player("Arthur", 100)
            {
                type = "Warrior",
                hp = 80,
                level = 2,
                exp = 10,
                gold = 50,
                armor = 5
            };
        }

        // Проверка конструктора

        [Test]
        public void Constructor_CorrectValues()
        {
            Assert.That(player.name, Is.EqualTo("Arthur"));
            Assert.That(player.maxHp, Is.EqualTo(100));
        }

        // Получение урона

        [TestCase(20, 60)]
        [TestCase(79, 1)]
        [TestCase(0, 80)]
        public void TakeDamage_ValidDamage(int damage, int expected)
        {
            Assert.That(player.TakeDamage(damage), Is.EqualTo(expected));
            Assert.That(player.hp, Is.EqualTo(expected));
        }

        [TestCase(-10)]
        [TestCase(80)]
        [TestCase(100)]
        public void TakeDamage_InvalidDamage(int damage)
        {
            Assert.That(player.TakeDamage(damage), Is.EqualTo(-1));
            Assert.That(player.hp, Is.EqualTo(80));
        }

        // Восстановление здоровья

        [TestCase(10, 90)]
        [TestCase(20, 100)]
        [TestCase(0, 80)]
        public void HealUp_ValidHeal(int heal, int expected)
        {
            Assert.That(player.HealUp(heal), Is.EqualTo(expected));
            Assert.That(player.hp, Is.EqualTo(expected));
        }

        [TestCase(-10)]
        [TestCase(21)]
        [TestCase(100)]
        public void HealUp_InvalidHeal(int heal)
        {
            Assert.That(player.HealUp(heal), Is.EqualTo(-1));
            Assert.That(player.hp, Is.EqualTo(80));
        }

        // Получение опыта

        [TestCase(20, 30)]
        [TestCase(100, 110)]
        [TestCase(0, 10)]
        public void GetExp_ValidExp(int exp, int expected)
        {
            Assert.That(player.GetExp(exp), Is.EqualTo(expected));
            Assert.That(player.exp, Is.EqualTo(expected));
        }

        [Test]
        public void GetExp_NegativeExp()
        {
            Assert.That(player.GetExp(-10), Is.EqualTo(-1));
            Assert.That(player.exp, Is.EqualTo(10));
        }

        // Получение золота

        [TestCase(25, 75)]
        [TestCase(100, 150)]
        [TestCase(0, 50)]
        public void GetMoney_ValidGold(int gold, int expected)
        {
            Assert.That(player.GetMoney(gold), Is.EqualTo(expected));
            Assert.That(player.gold, Is.EqualTo(expected));
        }

        [Test]
        public void GetMoney_NegativeGold()
        {
            Assert.That(player.GetMoney(-10), Is.EqualTo(-1));
            Assert.That(player.gold, Is.EqualTo(50));
        }

        // Расходование золота

        [TestCase(20, 30)]
        [TestCase(50, 0)]
        [TestCase(0, 50)]
        public void SpendMoney_ValidCost(int cost, int expected)
        {
            Assert.That(player.SpendMoney(cost), Is.EqualTo(expected));
            Assert.That(player.gold, Is.EqualTo(expected));
        }

        [TestCase(-10)]
        [TestCase(51)]
        [TestCase(100)]
        public void SpendMoney_InvalidCost(int cost)
        {
            Assert.That(player.SpendMoney(cost), Is.EqualTo(-1));
            Assert.That(player.gold, Is.EqualTo(50));
        }

        // Повышение уровня

        [TestCase(1, 3)]
        [TestCase(5, 7)]
        [TestCase(0, 2)]
        public void UpLevel_ValidLevel(int level, int expected)
        {
            Assert.That(player.UpLevel(level), Is.EqualTo(expected));
            Assert.That(player.level, Is.EqualTo(expected));
        }

        [Test]
        public void UpLevel_NegativeLevel()
        {
            Assert.That(player.UpLevel(-1), Is.EqualTo(-1));
            Assert.That(player.level, Is.EqualTo(2));
        }
    }
}