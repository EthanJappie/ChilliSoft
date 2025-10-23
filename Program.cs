using ChilliSoft.Helpers;
using System;

public class Program
{
    public static void Main(string[] args)
    {
        var usersFilePath = string.Empty;
        var menusFilePath = string.Empty;
        var outputFileName = string.Empty;

        if (args.Length == 0 || args.Length < 3)
        {
            Console.WriteLine("Required files not provided.");
            return;
        }

        usersFilePath = args[0];
        menusFilePath = args[1];
        outputFileName = args[2];

        try
        {
            var usersContents = File.ReadAllText(usersFilePath);
            var menusContents = File.ReadAllText(menusFilePath);

            if (!Validation.IsUserFileValid(usersContents))
            {
                Console.WriteLine("User File invalid.");
                return;
            }

            if (!Validation.IsMenuFileValid(menusContents))
            {
                Console.WriteLine("Menu File invalid.");
                return;
            }

            var processor = new InputDataProcessor
            {
                UserData = usersContents,
                MenuData = menusContents
            };

            var cleanUserData = processor.GetUserData();


            var jsonOutput = System.Text.Json.JsonSerializer.Serialize(cleanUserData, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(outputFileName, jsonOutput);
            Console.WriteLine($"Data processed successfully. Output written to {outputFileName}");
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(ex.Message);
        }
        
    }
}