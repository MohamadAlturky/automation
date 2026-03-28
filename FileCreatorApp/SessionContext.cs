using System;
using System.IO;

namespace FileCreatorApp;

public class SessionContext
{
    public string CurrentDirectory { get; private set; }
    public string FileExtension { get; private set; } = string.Empty;

    public SessionContext()
    {
        // Start in the current execution directory
        CurrentDirectory = Directory.GetCurrentDirectory();
    }

    public void SetExtension(string extension)
    {
        // Ensure the extension always starts with a dot
        FileExtension = extension.StartsWith(".") ? extension : $".{extension}";
    }

    public void SetDirectory(string newPath)
    {
        if (Directory.Exists(newPath))
        {
            CurrentDirectory = newPath;
        }
    }

    public bool TryGoUpOneLevel()
    {
        var parentInfo = Directory.GetParent(CurrentDirectory);
        if (parentInfo != null)
        {
            CurrentDirectory = parentInfo.FullName;
            return true;
        }
        return false; // We are at the root (e.g., C:\)
    }
}
