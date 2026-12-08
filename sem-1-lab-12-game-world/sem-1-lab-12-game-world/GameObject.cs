using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace GameReplay;

public abstract class GameObject
{
    public int X, Y;
    public abstract char MapSymbol { get; }
    public abstract string Interact(Player player);
    
    protected GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public class Monster : GameObject
{
    public override char MapSymbol => 'M';
    public override string Interact(Player player)
    {
        player.Damage(10);
        return $"Монстр нанёс 10 урона.";
    }
    public Monster(int x, int y) : base(x, y) 
    {
        
    }
}
public class Campfire : GameObject
{
    public override char MapSymbol => 'F';
    public override string Interact(Player player)
    {
        player.Heal(5);
        return $"Костёр восстановил здоровье на 5";
    }
    public Campfire(int x, int y) : base(x, y)
    {

    }
}
public class Chest : GameObject
{
    private bool _isOpen = false;
    public override char MapSymbol => _isOpen ? 'c' : 'C';
    public override string Interact(Player player)
    {
        if (!_isOpen)
        {
            _isOpen = true;
            return "Найден сундук!";
        }
        else
        {
            return "Сундук уже найден";
        }
    }
    public Chest(int x, int y) : base(x, y)
    {

    }
}

