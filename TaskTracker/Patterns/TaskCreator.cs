using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Patterns
{
    public abstract class TaskCreator
    {
        // Factory Method: each subclass decides which task to create
        public abstract TaskItem Create();
    }
}
