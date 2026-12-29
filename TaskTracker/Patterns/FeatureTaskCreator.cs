using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Patterns
{
    public class FeatureTaskCreator: TaskCreator
    {
        public override TaskItem Create() => new FeatureTask();
    }
}
