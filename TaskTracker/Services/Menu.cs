using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using TaskTracker.Models;
using TaskTracker.Patterns;
using System.Diagnostics;

namespace TaskTracker.Services;

public class Menu
{
    private readonly TaskManagerFacade _manager;

    public Menu(TaskManagerFacade manager) => _manager = manager;

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n1. Add task  2. List tasks  3. Update status  4. Edit task  5. Search  6. Sort  0. Exit");
            try
            {
                switch (Ask("Choice"))
                {
                    case "1": AddTask(); break;
                    case "2": ListTasks(); break;
                    case "3": UpdateStatus(); break;
                    case "4": EditTask(); break;
                    case "5": SearchTasks(); break;
                    case "6": SortTasks(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
            // A failed save should not close the program
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Could not save. Your change is not in the file yet: {ex.Message}");
                _manager.LogError(ex.Message);
            }
        }
    }

    private void AddTask()
    {
        TaskCreator creator = AskNumber("Type (1=Bug, 2=Feature)", 1, 2) == 1
            ? new BugTaskCreator()
            : new FeatureTaskCreator();
        
        TaskItem task = creator.Create();
        try
        {
            task.Title = Ask("Title");
            task.Assignee = Ask("Assignee");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            _manager.LogError(ex.Message);
            return;
        }

        task.DueDate = AskDate("Due date (yyyy-MM-dd)");
        task.Priority = (Priority)(AskNumber("Priority (1=Low, 2=Medium, 3=High)", 1, 3) - 1);

        _manager.AddTask(task);
        Console.WriteLine($"Task added with ID {task.Id}.");
    }

    private void ListTasks()
    {
        if (_manager.GetTasks().Count == 0) Console.WriteLine("No tasks yet.");
        foreach (TaskItem task in _manager.GetTasks()) Console.WriteLine(task);
    }

    private void UpdateStatus()
    {
        int id = AskNumber("Task ID", 1, int.MaxValue);
        var status = (TaskState)(AskNumber("Status (1=ToDo, 2=InProgress, 3=Done)", 1, 3) - 1);
        Console.WriteLine(_manager.UpdateStatus(id, status) ? "Updated." : "Task not found.");
    }
    private void EditTask()
    {
        TaskItem? task = _manager.FindTask(AskNumber("Task ID", 1, int.MaxValue));
        if (task == null)
        {
            Console.WriteLine("Task not found.");
            return;
        }

        Console.WriteLine("Press Enter to keep the current value.");

        string title = Ask($"Title [{task.Title}]");
        if (title != "") task.Title = title;

        string assignee = Ask($"Assignee [{task.Assignee}]");
        if (assignee != "") task.Assignee = assignee;

        while (true)
        {
            string input = Ask($"Due date [{task.DueDate:yyyy-MM-dd}]");
            if (input == "") break;
            if (DateTime.TryParseExact(input, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                task.DueDate = date;
                break;
            }
            Console.WriteLine("Use the format yyyy-MM-dd.");
        }

        while (true)
        {
            string input = Ask($"Priority [{task.Priority}] (1=Low, 2=Medium, 3=High)");
            if (input == "") break;
            if (int.TryParse(input, out int p) && p >= 1 && p <= 3)
            {
                task.Priority = (Priority)(p - 1);
                break;
            }
            Console.WriteLine("Enter 1, 2 or 3.");
        }

        _manager.SaveChanges(task);
        Console.WriteLine("Task updated.");
    }
    private void SearchTasks()
    {
        if (AskNumber("Search by (1=ID, 2=Title or assignee)", 1, 2) == 1)
        {
            TaskItem? task = _manager.FindTask(AskNumber("Task ID", 1, int.MaxValue));
            Console.WriteLine(task?.ToString() ?? "Task not found.");
            return;
        }

        string text = Ask("Search text");
        if (text == "")
        {
            Console.WriteLine("Search text cannot be empty.");
            return;
        }

        var results = _manager.SearchByText(text);
        if (results.Count == 0) Console.WriteLine("Task not found.");
        foreach (TaskItem task in results) Console.WriteLine(task);
    }

    private void SortTasks()
    {
        ISortStrategy strategy = AskNumber("Sort by (1=Deadline, 2=Priority)", 1, 2) == 1
            ? new SortByDeadline()
            : new SortByPriority();
        bool manual = AskNumber("Method (1=Insertion sort, 2=Built-in sort)", 1, 2) == 1;

        var watch = Stopwatch.StartNew();
        var sorted = _manager.SortTasks(strategy, manual);
        watch.Stop();

        foreach (TaskItem task in sorted) Console.WriteLine(task);
        Console.WriteLine($"Sorted by {strategy.Name} in {watch.Elapsed.TotalMilliseconds:F4} ms.");
    }

    private static string Ask(string prompt)
    {
        Console.Write($"{prompt}: ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    private static int AskNumber(string prompt, int min, int max)
    {
        while (true)
        {
            if (int.TryParse(Ask(prompt), out int n) && n >= min && n <= max) return n;
            Console.WriteLine("Invalid number, try again.");
        }
    }

    private static DateTime AskDate(string prompt)
    {
        while (true)
        {
            if (DateTime.TryParseExact(Ask(prompt), "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                return date;
            Console.WriteLine("Use the format yyyy-MM-dd.");
        }
    }
}
