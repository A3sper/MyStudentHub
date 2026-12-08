namespace GameReplay;
public class Player
{
    public int Health { get; private set; }

    public Player()
    {
        Health = 30;
    }
    public void Damage(int damage)
    {
        Health = Math.Max(Health - damage, 0);
    }

    public void Heal(int heal)
    {
        Health = Math.Min(Health + heal, 30); 
    }



}
