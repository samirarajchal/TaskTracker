using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using TaskTracker.Models;

namespace TaskTracker.Data;

public class JsonTaskRepository : ITaskRepository
{
    private readonly string _path;
    private readonly List<TaskItem> _tasks = new();

    public string? LoadWarning { get; private set; }

    public JsonTaskRepository(string path)
    {
        _path = path;
        Load();
    }

    public void Add(TaskItem task)
    {
        task.Id = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;
        _tasks.Add(task);
        Save();
    }

    public IReadOnlyList<TaskItem> GetAll() => _tasks;

    public TaskItem? FindById(int id) => _tasks.Find(t => t.Id == id);

    public void Save()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(_path, JsonSerializer.Serialize(_tasks, options));
    }

    private void Load()
    {
        if (!File.Exists(_path)) return;   // first run

        try
        {
            var loaded = JsonSerializer.Deserialize<List<TaskItem>>(File.ReadAllText(_path));
            if (loaded != null) _tasks.AddRange(loaded.Where(t => t != null));
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or ArgumentException)
        {
            File.Copy(_path, _path + ".bak", true);   // keep the bad file
            LoadWarning = "Data file was damaged. A backup was saved as tasks.json.bak.";
        }
    }
}