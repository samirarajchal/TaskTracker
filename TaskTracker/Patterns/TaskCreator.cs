using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Patterns
{
    // Factory Method: subclasses decide which type of task to create
    public abstract class TaskCreator
    {
        public abstract TaskItem Create();
    }
}
