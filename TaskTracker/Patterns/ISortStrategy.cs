using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Patterns;

public interface ISortStrategy
{
    string Name { get; }
    int Compare(TaskItem a, TaskItem b);
}
