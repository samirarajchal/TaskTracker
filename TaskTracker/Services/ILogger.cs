using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Services;

public interface ILogger
{
    void Log(string message);
}
