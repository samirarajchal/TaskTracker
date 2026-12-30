using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Data;

public interface ITaskRepository
{
    void Add(TaskItem task);
    IReadOnlyList<TaskItem> GetAll();
    TaskItem? FindById(int id);
    void Save();
}
