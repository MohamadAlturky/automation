using System;
using System.IO;
using System.Linq;

namespace FileCreatorApp;

public class AppFlowManager
{
    private readonly SessionContext _context;

    public AppFlowManager(SessionContext context)
    {
        _context = context;
    }

    public void Start()
    {
        PromptForExtension();
        RunMainLoop();
    }

    private void PromptForExtension()
    {
        Console.Clear();
        Console.WriteLine("=== File Creator App ===");
        Console.WriteLine("Select the file extension for this session:");
        Console.WriteLine("1. .txt (Text File)");
        Console.WriteLine("2. .md (Markdown File)");
        Console.WriteLine("3. .cs (C# Class)");
        Console.WriteLine("4. Custom...");

        Console.Write("\nEnter choice (1-4): ");
        var choice = Console.ReadLine();

        string ext = choice switch
        {
            "1" => ".txt",
            "2" => ".md",
            "3" => ".cs",
            _ => GetCustomExtension(),
        };

        _context.SetExtension(ext);
    }

    private string GetCustomExtension()
    {
        Console.Write("Enter your custom extension (e.g., json): ");
        return Console.ReadLine() ?? ".txt";
    }

    private void RunMainLoop()
    {
        bool isRunning = true;

        while (isRunning)
        {
            Console.Clear();
            Console.WriteLine($"Session Extension: {_context.FileExtension}");
            Console.WriteLine($"Current Directory: {_context.CurrentDirectory}\n");

            // Get subdirectories
            string[] subDirs = [];
            try
            {
                subDirs = Directory.GetDirectories(_context.CurrentDirectory);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("[!] Access denied to read subfolders here.");
            }

            // Display Menu
            Console.WriteLine("Options:");
            Console.WriteLine("[0] Create a new file here");
            Console.WriteLine("[1] Go UP one folder (..)");

            Console.WriteLine("\nSubfolders:");
            for (int i = 0; i < subDirs.Length; i++)
            {
                // Offset by 2 since 0 and 1 are used above
                Console.WriteLine($"[{i + 2}] {Path.GetFileName(subDirs[i])}");
            }

            Console.WriteLine("\n[E] Exit Application");
            Console.Write("\nSelect an option: ");

            var input = Console.ReadLine()?.Trim().ToUpper();

            if (input == "E")
            {
                isRunning = false;
                continue;
            }

            HandleMenuSelection(input, subDirs);
        }
    }

    private void HandleMenuSelection(string? input, string[] subDirs)
    {
        if (!int.TryParse(input, out int selection))
            return;

        if (selection == 0)
        {
            CreateFileFlow();
        }
        else if (selection == 1)
        {
            if (!_context.TryGoUpOneLevel())
            {
                ShowMessage("You are already at the root directory.");
            }
        }
        else if (selection >= 2 && selection < subDirs.Length + 2)
        {
            // Enter the selected subdirectory
            string selectedFolder = subDirs[selection - 2];
            _context.SetDirectory(selectedFolder);
        }
    }

    private void CreateFileFlow()
    {
        Console.Write($"\nEnter file name (without {_context.FileExtension}): ");
        string? fileName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(fileName))
        {
            ShowMessage("File name cannot be empty.");
            return;
        }

        string fullPath = Path.Combine(
            _context.CurrentDirectory,
            fileName + _context.FileExtension
        );

        try
        {
            if (File.Exists(fullPath))
            {
                ShowMessage("File already exists!");
                return;
            }

            // Create an empty file and close the stream immediately
            File.Create(fullPath).Dispose();
            ShowMessage($"Success! Created: {fileName}{_context.FileExtension}");
        }
        catch (Exception ex)
        {
            ShowMessage($"Error creating file: {ex.Message}");
        }
    }

    private void ShowMessage(string message)
    {
        Console.WriteLine($"\n{message}");
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}
