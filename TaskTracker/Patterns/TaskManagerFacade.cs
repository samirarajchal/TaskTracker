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
    public TaskItem? FindTask(int id) => _repository.FindById(id);

    public void SaveChanges(TaskItem task)
    {
        _repository.Save();
        _logger.Log($"Task {task.Id} details updated");
    }
}