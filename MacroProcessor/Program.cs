using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;


public class MacroDefinition
{
    public string Name { get; set; }
    public List<string> Parameters { get; set; }
    public string Body { get; set; }

    public MacroDefinition(string name, List<string> parameters, string body)
    {
        Name = name;
        Parameters = parameters;
        Body = body;
    }
}

public class MacroProcessor
{
    private readonly Dictionary<string, MacroDefinition> _macros = new Dictionary<string, MacroDefinition>();

    private readonly Regex _macroCallRegex = new Regex(@"\b([a-zA-Z_]\w*)\(([^)]*)\)", RegexOptions.Compiled);

    public void RegisterMacro(string name, string[] parameters, string body)
    {
        if (_macros.ContainsKey(name))
        {
            Console.WriteLine($"[Warning] Макрос '{name}' перезаписано.");
        }
        _macros[name] = new MacroDefinition(name, parameters.ToList(), body);
    }

    public string ProcessText(string inputText)
    {
        return _macroCallRegex.Replace(inputText, MatchEvaluator);
    }

    private string MatchEvaluator(Match match)
    {
        string macroName = match.Groups[1].Value;//name
        string argsString = match.Groups[2].Value;//args

        if (!_macros.TryGetValue(macroName, out MacroDefinition macro))
        {
            return $"<! Error: Макрос '{macroName}' не знайдено !>";
        }


        var args = argsString.Split(new[] { ',' }, StringSplitOptions.None)
                             .Select(a => a.Trim())
                             .ToList();

        if (string.IsNullOrWhiteSpace(argsString) && args.Count == 1 && string.IsNullOrEmpty(args[0]))
        {
            args.Clear();
        }

        if (args.Count != macro.Parameters.Count)
        {
            return $"<! Error: Макрос '{macroName}' очікує {macro.Parameters.Count} аргументів, а отримано {args.Count} !>";
        }

        string processedBody = macro.Body;

        for (int i = 0; i < macro.Parameters.Count; i++)
        {
            string paramPlaceholder = "{" + macro.Parameters[i] + "}";
            string argValue = args[i];

            processedBody = processedBody.Replace(paramPlaceholder, argValue);
        }

        return processedBody;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var processor = new MacroProcessor();

        Console.WriteLine("--- Реєстрація макросів ---");

        processor.RegisterMacro(
            name: "MIN",
            parameters: new[] { "a", "b" },
            body: "(( {a} < {b} ) ? {a} : {b})"
        );

        processor.RegisterMacro(
            name: "SUM",
            parameters: new[] {"a", "b" },
            body: "({a} + {b})"
        );

        processor.RegisterMacro(
            name: "GREET",
            parameters: new[] { "name" },
            body: "Hello, {name}! Welcome to the system."
        );

        processor.RegisterMacro(
            name: "TAG",
            parameters: new[] { "tag", "content" },
            body: "<{tag}>{content}</{tag}>"
        );

        Console.WriteLine("--- Макроси зареєстровано! ---");

        string sourceText = @"
            Example:
            int minValue1 = MIN(10, 20);
            int minValue2 = MIN(x, y);
            int sumVal = SUM(4, 5)

            GREET(User123)

            TAG(div, Content inside div)
            TAG(span, Some text)

            Errors test:
            UNKNOWN(1, 2)
            MIN(10)
            ";

        Console.WriteLine("\n--- Вхідний текст ---");
        Console.WriteLine(sourceText);

        string result = processor.ProcessText(sourceText);

        Console.WriteLine("\n--- Результат обробки ---");
        Console.WriteLine(result);

        Console.ReadKey();
    }
}