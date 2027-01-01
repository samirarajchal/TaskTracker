using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Patterns;

public class SortByDeadline : ISortStrategy
{
    public string Name => "Deadline";

    public int Compare(TaskItem a, TaskItem b)
    {
        int result = a.DueDate.CompareTo(b.DueDate);   // earliest first
        return result != 0 ? result : a.Id.CompareTo(b.Id);
    }
}
