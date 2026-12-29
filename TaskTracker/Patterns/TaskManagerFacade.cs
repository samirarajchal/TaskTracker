using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Data;
using TaskTracker.Models;

namespace TaskTracker.Patterns;

public class TaskManagerFacade
{
    private readonly ITaskRepository _repository;

    public TaskManagerFacade(ITaskRepository repository) => _repository = repository;

    public void AddTask(TaskItem task) => _repository.Add(task);

    public IReadOnlyList<TaskItem> GetTasks() => _repository.GetAll();

    public bool UpdateStatus(int id, TaskState status)
    {
        TaskItem? task = _repository.FindById(id);
        if (task == null) return false;
        task.Status = status;
        return true;
    }
}
