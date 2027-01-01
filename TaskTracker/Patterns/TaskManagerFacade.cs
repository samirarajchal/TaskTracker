using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Data;
using TaskTracker.Models;
using TaskTracker.Services;

namespace TaskTracker.Patterns;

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
        var sortedById = _repository.GetAll().OrderBy(t => t.Id).ToList();
        return TaskAlgorithms.BinarySearchById(sortedById, id);
    }

    // Linear search: checks every task
    public List<TaskItem> SearchByText(string text) =>
        _repository.GetAll()
            .Where(t => t.Title.Contains(text, StringComparison.OrdinalIgnoreCase)
                     || t.Assignee.Contains(text, StringComparison.OrdinalIgnoreCase))
            .ToList();

    public List<TaskItem> SortTasks(ISortStrategy strategy, bool manual) =>
        manual
            ? TaskAlgorithms.InsertionSort(_repository.GetAll(), strategy)
            : TaskAlgorithms.BuiltInSort(_repository.GetAll(), strategy);

    public void SaveChanges(TaskItem task)
    {
        _repository.Save();
        _logger.Log($"Task {task.Id} details updated");
    }
}