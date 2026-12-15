namespace TodoApp;

public enum Priority { High, Medium, Low }

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool Done { get; set; }
    public Priority Priority { get; set; }
}

public class TaskManager
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;

    public void AddTask(string title, Priority priority = Priority.Medium)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be empty");
        _tasks.Add(new TaskItem { Id = _nextId++, Title = title, Done = false, Priority = priority });
    }

    public void MarkDone(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id)
            ?? throw new ArgumentException($"Task with id {id} not found");
        task.Done = true;
    }

    public IReadOnlyList<TaskItem> GetTasks() => _tasks;
}
