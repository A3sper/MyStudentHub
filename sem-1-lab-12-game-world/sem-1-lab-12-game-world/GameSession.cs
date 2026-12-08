using System.Text;

namespace GameReplay;
internal class GameSession : IReplaySession
{
    private World _world;
    private List<ReplayCell> _interactions;
    private StringBuilder _log = new StringBuilder();
    private int _completedSteps;
    private ReplayCell? _LastTarget;

    public GameSession(string worldPath, string interactionsPath)
    {
        _world = World.Load(worldPath);
        _interactions = LoadInteractions(interactionsPath);
    }

    private static List<ReplayCell> LoadInteractions(string path)
    {
        string[] lines = File.ReadAllLines(path);
        List<ReplayCell> cells = new List<ReplayCell>();
        int x, y;
        foreach (string line in lines) 
        {
            string[] parts = line.Split('|');
            x = int.Parse(parts[0]);
            y = int.Parse(parts[1]);
            cells.Add(new ReplayCell(x, y));
        }
        return cells;
    }

    public void Step()
    {
        if (_completedSteps == _interactions.Count)
        {
            return;
        }
        ReplayCell target = _interactions[_completedSteps];
        _LastTarget = target;

        GameObject? obj = _world.FindAt(target.X, target.Y);

        string result;

        int oldHealth = _world.Player.Health;
        if (obj == null)
        {
            result = "Объект для взаимодействия отсутствует";
        }
        else
        {
            result = obj.Interact(_world.Player);
        }
        
        if (oldHealth != _world.Player.Health)
        {
            result += $"\n Текущее здоровье {_world.Player.Health}";
        }
        _completedSteps++;

        _log.AppendGameEvent(_completedSteps, target.X, target.Y, result);

        if (_completedSteps == _interactions.Count)
        {
            _log.AppendLine($"Итоговое здоровье игрока {_world.Player.Health}");
            File.WriteAllText("game.log", _log.ToString());
        }

    }
    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(_world.GetMapRows(), _world.Player.Health, _completedSteps, _interactions.Count, _LastTarget, _log.ToString());
    }

}
