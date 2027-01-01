using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Models;
using TaskTracker.Patterns;

namespace TaskTracker.Services;

public static class TaskAlgorithms
{
    // Manual insertion sort
    public static List<TaskItem> InsertionSort(IEnumerable<TaskItem> tasks, ISortStrategy strategy)
    {
        var list = new List<TaskItem>(tasks);   // copy, original stays unchanged

        for (int i = 1; i < list.Count; i++)
        {
            TaskItem current = list[i];
            int j = i - 1;

            while (j >= 0 && strategy.Compare(list[j], current) > 0)
            {
                list[j + 1] = list[j];   // shift right
                j--;
            }
            list[j + 1] = current;
        }
        return list;
    }

    // Built-in sort, for comparison
    public static List<TaskItem> BuiltInSort(IEnumerable<TaskItem> tasks, ISortStrategy strategy)
    {
        var list = new List<TaskItem>(tasks);
        list.Sort(strategy.Compare);
        return list;
    }

    // Binary search by ID: the list must be sorted by ID
    public static TaskItem? BinarySearchById(IReadOnlyList<TaskItem> sortedById, int id)
    {
        int low = 0;
        int high = sortedById.Count - 1;

        while (low <= high)
        {
            int mid = low + (high - low) / 2;

            if (sortedById[mid].Id == id) return sortedById[mid];
            if (sortedById[mid].Id < id) low = mid + 1;
            else high = mid - 1;
        }
        return null;
    }
}
