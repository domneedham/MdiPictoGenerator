using System.Text;
using System.Text.Json;

class Program
{
    static async Task Main(string[] args)
    {
        var parsed = ParseArgs(args);

        if (parsed.ContainsKey("h") || parsed.ContainsKey("help") || args.Length == 0)
        {
            PrintHelp();
            return;
        }

        if (!parsed.TryGetValue("o", out var outputFile))
        {
            Console.WriteLine("❌ Missing required argument: --output / -o <file.cs>");
            PrintHelp();
            return;
        }

        // Require .cs extension
        if (!outputFile.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine("❌ Output file must have a .cs extension.");
            Environment.Exit(1);
        }

        // If only a file name is given, write to the current directory
        if (string.IsNullOrWhiteSpace(Path.GetDirectoryName(outputFile)))
        {
            outputFile = Path.Combine(Directory.GetCurrentDirectory(), outputFile);
        }

        // Namespace and class defaults
        var ns = parsed.ContainsKey("n") ? parsed["n"] : "MdiPictoGenerator";
        var className = parsed.ContainsKey("c") ? parsed["c"] : "MdiIcons";

        const string mdiVersion = "7.4.47";

        // Download meta.json from unpkg
        var url = $"https://unpkg.com/@mdi/svg@{mdiVersion}/meta.json";
        Console.WriteLine($"⬇️ Downloading meta.json from {url} ...");

        using var http = new HttpClient();
        var json = await http.GetStringAsync(url);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var icons = JsonSerializer.Deserialize<IconMeta[]>(json, options);

        var sb = new StringBuilder();
        sb.AppendLine($"namespace {ns}");
        sb.AppendLine("{");
        sb.AppendLine("    /// <summary>");
        sb.AppendLine("    /// Material Design Icons by Pictogrammers");
        sb.AppendLine($"    /// Built from @mdi/svg@{mdiVersion}");
        sb.AppendLine("    /// </summary>");
        sb.AppendLine($"    public static class {className}");
        sb.AppendLine("    {");

        foreach (var icon in icons!)
        {
            var safeName = ToPascalCase(icon.Name);

            sb.AppendLine("        /// <summary>");
            sb.AppendLine($"        /// Icon: {icon.Name}");
            sb.AppendLine($"        /// Aliases: {(icon.Aliases != null && icon.Aliases.Length > 0 ? string.Join(", ", icon.Aliases) : "[]")}");
            sb.AppendLine($"        /// Tags: {(icon.Tags != null && icon.Tags.Length > 0 ? string.Join(", ", icon.Tags) : "[]")}");
            sb.AppendLine($"        /// Styles: {(icon.Styles != null && icon.Styles.Length > 0 ? string.Join(", ", icon.Styles) : "[]")}");
            sb.AppendLine($"        /// Author: {icon.Author}");
            sb.AppendLine($"        /// Version: {icon.Version}");
            sb.AppendLine($"        /// Deprecated: {icon.Deprecated}");
            sb.AppendLine($"        /// Codepoint: U+{icon.Codepoint}");
            sb.AppendLine("        /// </summary>");

            if (icon.Deprecated)
            {
                sb.AppendLine("        [Obsolete(\"This icon is marked deprecated in Material Design Icons.\")]");
            }

            sb.AppendLine($"        public const string {safeName} = \"\\u{icon.Codepoint}\";");
            sb.AppendLine();
        }

        sb.AppendLine("    }");
        sb.AppendLine("}");

        Directory.CreateDirectory(Path.GetDirectoryName(outputFile)!);
        await File.WriteAllTextAsync(outputFile, sb.ToString());
        Console.WriteLine($"✅ Generated {outputFile} (namespace: {ns}, class: {className})");
    }

    static string ToPascalCase(string name)
    {
        var parts = name.Split('-', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < parts.Length; i++)
            parts[i] = char.ToUpper(parts[i][0]) + parts[i].Substring(1);
        return string.Join("", parts);
    }

    static Dictionary<string, string> ParseArgs(string[] args)
    {
        var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < args.Length; i++)
        {
            var arg = args[i];

            if (arg.StartsWith("--"))
            {
                var key = arg.Substring(2).ToLowerInvariant();
                if (i + 1 < args.Length && !args[i + 1].StartsWith('-'))
                {
                    dict[key] = args[i + 1];
                    i++;
                }
                else
                {
                    dict[key] = "true"; // flag without value
                }
            }
            else if (arg.StartsWith('-') && arg.Length == 2)
            {
                var key = arg.Substring(1).ToLowerInvariant();
                if (i + 1 < args.Length && !args[i + 1].StartsWith('-'))
                {
                    dict[key] = args[i + 1];
                    i++;
                }
                else
                {
                    dict[key] = "true";
                }
            }
        }

        return dict;
    }

    static void PrintHelp()
    {
        Console.WriteLine(@"
MdiPictoGenerator - Generate C# constants from Material Design Icons meta.json

Usage:
  dotnet run --output ./MdiIcons.cs [--namespace My.Namespace] [--class MyClass]
  dotnet run -o ./MdiIcons.cs -n My.Namespace -c MyClass

Options:
  -o, --output       Required. Output .cs file path
  -n, --namespace    Optional. Namespace to use (default: MdiPictoGenerator)
  -c, --class        Optional. Class name (default: MdiIcons)
  -h, --help         Show this help message
");
    }
}

record IconMeta(
    string Id,
    string BaseIconId,
    string Name,
    string Codepoint,
    string[] Aliases,
    string[] Tags,
    string[] Styles,
    string Author,
    string Version,
    bool Deprecated
);

