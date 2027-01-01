using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Patterns;

// Strategy: each class provides a different way to order tasks
public interface ISortStrategy
{
    string Name { get; }
    int Compare(TaskItem a, TaskItem b);
}
