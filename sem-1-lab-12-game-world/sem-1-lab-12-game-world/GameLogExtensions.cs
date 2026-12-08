using System.Text;

namespace GameReplay;

internal static class GameLogExtensions
{
    public static void AppendGameEvent(this StringBuilder builder, int step, int x, int y, string result)
    {
        builder.AppendLine($"Ход {step}. ({x}, {y}). {result}");
    }
}

