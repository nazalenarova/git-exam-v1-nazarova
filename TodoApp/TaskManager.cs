namespace TodoApp;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool Done { get; set; }
}

public class TaskManager
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;

    public void AddTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be empty");
        _tasks.Add(new TaskItem { Id = _nextId++, Title = title, Done = false });
    }

    public IReadOnlyList<TaskItem> GetTasks() => _tasks;
}
