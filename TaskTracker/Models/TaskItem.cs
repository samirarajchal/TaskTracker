using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace TaskTracker.Models;

// Lets JSON remember whether a saved task is a Bug or a Feature
[JsonDerivedType(typeof(BugTask), "bug")]
[JsonDerivedType(typeof(FeatureTask), "feature")]
public abstract class TaskItem
{
    private string _title = "";
    private string _assignee = "";

    public int Id { get; set; }

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Title cannot be empty.");
            _title = value.Trim();
        }
    }

    public string Assignee
    {
        get => _assignee;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Assignee cannot be empty.");
            _assignee = value.Trim();
        }
    }

    public DateTime DueDate { get; set; }
    public Priority Priority { get; set; }
    public TaskState Status { get; set; } = TaskState.ToDo;

    public abstract string TypeName { get; }

    public bool IsOverdue() =>
        Status != TaskState.Done && DueDate.Date < DateTime.Today;

    public override string ToString() =>
        $"{Id} | {TypeName} | {Title} | {Assignee} | {DueDate:yyyy-MM-dd} | {Priority} | {Status}";
}