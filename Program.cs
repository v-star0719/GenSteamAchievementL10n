// See https://aka.ms/new-console-template for more information

//第一行必须是steam语言名字
//第一列是steam的key

using System.Text;

const int CONENT_START_LINE = 3;//第几行开始有内容
var sourcePath = "Source.txt";
var targetPath = "Output.txt";

if (!File.Exists(sourcePath))
{
    Console.WriteLine($"source file is not exist: {sourcePath}");
    return;
}

var text = File.ReadAllText(sourcePath).Replace("\r", "");
var lines = text.Split('\n');
var grid = new List<string[]>();

for (var i = 0; i < lines.Length; i++)
{
    var line = lines[i];
    if (!string.IsNullOrEmpty(line))
    {
        grid.Add(line.Split('\t'));
        if (i > 0 && grid[0].Length != grid[^1].Length)
        {
            Console.WriteLine($"language count not equal to title count: line={line+1}");
            Console.ReadKey(); 
            return;
        }
    }
}

var sb = new StringBuilder();
sb.AppendLine("\"lang\"");
sb.AppendLine("{");

var titles = grid[0];
var n = 0;
for (int i = 1; i < titles.Length; i++)
{
    if (string.IsNullOrEmpty(titles[i]))
    {
        continue;
    }

    n++;
    sb.AppendLine($"\t\"{titles[i]}\"");
    sb.AppendLine("\t{");
    sb.AppendLine($"\t\t\"Tokens\"");
    sb.AppendLine("\t\t{");
    for(int j = CONENT_START_LINE; j < grid.Count; j++)
    {
        var line = grid[j];
        sb.AppendLine($"\t\t\t\"{line[0]}\"\t\"{line[i]}\"");
    }
    sb.AppendLine("\t\t}");
    sb.AppendLine("\t}");
}

sb.AppendLine("}");
File.WriteAllText(targetPath, sb.ToString());

Console.WriteLine($"Finished: {n}");
Console.ReadKey();