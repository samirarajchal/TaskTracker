using TaskTracker.Data;
using TaskTracker.Patterns;
using TaskTracker.Services;

var repository = new JsonTaskRepository();
var manager = new TaskManagerFacade(repository);
new Menu(manager).Run();