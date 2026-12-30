using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Services;

public class FileLogger : ILogger
{
    private readonly string _path;

    public FileLogger(string path) => _path = path;

    public void Log(string message)
    {
        try
        {
            File.AppendAllText(_path,
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Could not write log: {ex.Message}");
        }
    }
}