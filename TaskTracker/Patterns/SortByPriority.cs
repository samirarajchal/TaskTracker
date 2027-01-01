using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Patterns;

public class SortByPriority : ISortStrategy
{
    public string Name => "Priority";

    public int Compare(TaskItem a, TaskItem b)
    {
        int result = b.Priority.CompareTo(a.Priority);   // High first
        return result != 0 ? result : a.Id.CompareTo(b.Id);
    }
}
