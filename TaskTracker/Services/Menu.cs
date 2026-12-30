using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using TaskTracker.Models;
using TaskTracker.Patterns;

namespace TaskTracker.Services;

public class Menu
{
    private readonly TaskManagerFacade _manager;

    public Menu(TaskManagerFacade manager) => _manager = manager;

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n1. Add task  2. List tasks  3. Update status  0. Exit");
            switch (Ask("Choice"))
            {
                case "1": AddTask(); break;
                case "2": ListTasks(); break;
                case "3": UpdateStatus(); break;
                case "0": return;
                default: Console.WriteLine("Invalid choice."); break;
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
