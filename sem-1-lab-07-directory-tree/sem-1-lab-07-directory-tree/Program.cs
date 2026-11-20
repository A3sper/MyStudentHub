using System;
using System.IO;
using System.Runtime;
using System.Xml.Linq;

public class TreeBuilder
{
    // Current line in file
    private static int _lineIndex;

    // Current nesting level
    private static int _depth;

    // File content
    private static string[] _lines = null!;
    private static bool flag = true;
    private static void Main()
    {
        _lines = File.ReadAllLines("tree.txt");

        Console.WriteLine(_lines[0]);

        _lineIndex = 1;

        PrintTree();

        Console.ReadLine();
    }

    private static void PrintTree()
    {
        while (_lineIndex < _lines.Length)
        {
            var line = _lines[_lineIndex].Trim();

            if (line == "")
            {
                _lineIndex++;
                continue;
            }

            if (line == "END")
            {
                _depth--;
                flag = false;
            }
            
            if (line.StartsWith("BEGIN "))
            {
                var name = line.Substring(5);
                if (_lines[_lineIndex+1].Trim() == "END")
                {
                    if (_lines.Length > _lineIndex + 2)
                    {
                        if (_lines[_lineIndex + 2].Trim() == "END")
                        {
                            Console.WriteLine("└─" + name);
                            _lineIndex++;
                            continue;
                        }
                        else
                        {
                            _depth--;
                        }
                    }
                    else if(_lines.Length == _lineIndex + 2)
                    {
                        Console.WriteLine("└─" + name);
                        break;
                    }
                    else
                    {
                        _depth--;
                    }
                }
                Console.WriteLine("├─" + name);
                Console.Write(GetIndent());
                _depth++;

            }

            _lineIndex++;
        }
    }

    private static string GetIndent()
    {
        var result = "";

        for (var i = 0; i <= _depth; i++)
        {
            result += "│ ";
        }

        return result;
    }
}

// первое, что я исправил
//после того, как функция выходила из GetIndent, 
//она сразу же заново вызывала PrintTree(), 
//соответственно стек забивался, 
//а в консоль шла куча мусора, т.к. 
//lineIndex никогда не увеличивался, 
//а цикл никогда не заканчивался


// второе
//Console.Write(GetIndent());
//Console.WriteLine("├─" + name);
// поменял эти две строчки месами

// третье
// убрал return, в условие, где строка эквивалентна "END"
// убрал _lineIndex++, иначе он выполнялся дважды и строка могла просто скипнуться
// глубину нужно убирать не на один, а на два, иначе при следующем

//убрал увеличение индекса на два в первой проверке

// добавил, проверку в блок с условием на "BEGIN", если следующее слово "END", тогда глубина уменьшается.
// + проверка, если подряд идут два END, значит ветка точно закрывается и глубина падает как минимум на 2, поэтому я вывожу новый значок "└─" и пропускаю итерацию цикла 