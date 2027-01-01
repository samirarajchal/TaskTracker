using TaskTracker.Data;
using TaskTracker.Patterns;
using TaskTracker.Services;

var logger = new FileLogger(Path.Combine(AppContext.BaseDirectory, "log.txt"));

try
{
    var repository = new JsonTaskRepository(
        Path.Combine(AppContext.BaseDirectory, "tasks.json"));

    if (repository.LoadWarning != null)
    {
        Console.WriteLine(repository.LoadWarning);
        logger.Log(repository.LoadWarning);
    }

    logger.Log("Program started");
    new Menu(new TaskManagerFacade(repository, logger)).Run();
    logger.Log("Program closed");
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
{
    Console.WriteLine($"File error: {ex.Message}");
    logger.Log($"File error: {ex.Message}");
}