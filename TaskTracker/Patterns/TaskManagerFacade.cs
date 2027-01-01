using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Data;
using TaskTracker.Models;
using TaskTracker.Services;

namespace TaskTracker.Patterns;

// Facade: gives the menu one simple way to use storage, logging and sorting
public class TaskManagerFacade
{
    private readonly ITaskRepository _repository;
    private readonly ILogger _logger;

    public TaskManagerFacade(ITaskRepository repository, ILogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public void AddTask(TaskItem task)
    {
        _repository.Add(task);
        _logger.Log($"Task {task.Id} created");
    }

    public IReadOnlyList<TaskItem> GetTasks() => _repository.GetAll();

    public bool UpdateStatus(int id, TaskState status)
    {
        TaskItem? task = _repository.FindById(id);
        if (task == null) return false;

        task.Status = status;
        _repository.Save();
        _logger.Log($"Task {id} status changed to {status}");
        return true;
    }
    public TaskItem? FindTask(int id)
    {
        TaskItem? task = _repository.FindById(id);
        _logger.Log($"Search by ID {id}: {(task == null ? "not found" : "found")}");
        return task;
    }

    // Linear search: text can match anywhere, so every task is checked
    public List<TaskItem> SearchByText(string text)
    {
        var results = _repository.GetAll()
            .Where(t => t.Title.Contains(text, StringComparison.OrdinalIgnoreCase)
                     || t.Assignee.Contains(text, StringComparison.OrdinalIgnoreCase))
            .ToList();
        _logger.Log($"Search for '{text}': {results.Count} result(s)");
        return results;
    }

    public List<TaskItem> SortTasks(ISortStrategy strategy, bool manual)
    {
        _logger.Log($"Sorted by {strategy.Name} ({(manual ? "insertion" : "built-in")} sort)");
        return manual
            ? TaskAlgorithms.InsertionSort(_repository.GetAll(), strategy)
            : TaskAlgorithms.BuiltInSort(_repository.GetAll(), strategy);
    }

    public void LogError(string message) => _logger.Log($"ERROR: {message}");
    public void SaveChanges(TaskItem task)
    {
        _repository.Save();
        _logger.Log($"Task {task.Id} details updated");
    }
}