using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Data;

public class JsonTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _tasks = new();

    public void Add(TaskItem task)
    {
        // unique ID
        task.Id = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;
        _tasks.Add(task);
    }

    public IReadOnlyList<TaskItem> GetAll() => _tasks;

    public TaskItem? FindById(int id) => _tasks.Find(t => t.Id == id);
}
