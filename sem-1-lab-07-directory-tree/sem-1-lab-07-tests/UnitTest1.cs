
using System;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;

[TestFixture]
[NonParallelizable]
public class TreeBuilderTests
{
    private string RunTree(string[] lines)
    {
        var type = typeof(TreeBuilder);
        var flags = BindingFlags.NonPublic | BindingFlags.Static;

        type.GetField("_lines", flags)!.SetValue(null, lines);
        type.GetField("_lineIndex", flags)!.SetValue(null, 1);
        type.GetField("_depth", flags)!.SetValue(null, 0);
        type.GetField("flag", flags)!.SetValue(null, true);

        var method = type.GetMethod("PrintTree", flags)!;

        var original = Console.Out;
        using var writer = new StringWriter();

        try
        {
            Console.SetOut(writer);
            Console.WriteLine(lines[0]);

            method.Invoke(null, null);

            return Regex.Replace(
                writer.ToString(),
                @"([├└]─) ",
                "$1"
            );
        }
        finally
        {
            Console.SetOut(original);
        }
    }

    [Test]
    public void Test1_RootOnly()
    {
        var lines = new[] { "A" };

        Assert.That(
            RunTree(lines),
            Is.EqualTo("A" + Environment.NewLine)
        );
    }

    [Test]
    public void Test2_OneFolder()
    {
        var lines = new[]
        {
            "A",
            "BEGIN B",
            "END"
        };

        var expected = "A\n└─B\n";

        Assert.That(
            RunTree(lines).Replace("\r\n", "\n"),
            Is.EqualTo(expected)
        );
    }

    [Test]
    public void Test3_TwoFolders()
    {
        var lines = new[]
        {
            "A",
            "BEGIN B",
            "END",
            "BEGIN C",
            "END"
        };

        var expected = "A\n├─B\n└─C\n";

        Assert.That(
            RunTree(lines).Replace("\r\n", "\n"),
            Is.EqualTo(expected)
        );
    }

    [Test]
    public void Test4_NestedFolders()
    {
        var lines = new[]
        {
            "A",
            "BEGIN B",
            "BEGIN C",
            "END",
            "BEGIN D",
            "END",
            "END",
            "BEGIN E",
            "END"
        };

        var expected =
            "A\n" +
            "├─B\n" +
            "│ ├─C\n" +
            "│ └─D\n" +
            "└─E\n";

        Assert.That(
            RunTree(lines).Replace("\r\n", "\n"),
            Is.EqualTo(expected)
        );
    }

    [Test]
    public void Test5_EmptyLines()
    {
        var lines = new[]
        {
            "A",
            "",
            "BEGIN B",
            "END",
            "",
            "BEGIN C",
            "END"
        };

        var expected = "A\n├─B\n└─C\n";

        Assert.That(
            RunTree(lines).Replace("\r\n", "\n"),
            Is.EqualTo(expected)
        );
    }
}
