namespace GameReplay;

public class Program
{
    public static void Main()
    {
        GameSession session = new GameSession(
            "world.txt", "interactions.txt");
        ReplayScreen.Run(session);
    }
}