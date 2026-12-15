using Microsoft.EntityFrameworkCore;
using mini_jira;

using var dbContext = new AppDbContext();
await dbContext.Database.MigrateAsync();
ITaskRepository repository = new EfTaskRepository(dbContext);
//ITaskRepository repository = new JsonTaskRepository("tasks.json");
var taskService = new TaskService(repository);

while (true)
{
    Console.WriteLine("\n=== Mini-Jira ===");
    Console.WriteLine("1. Добавить задачу");
    Console.WriteLine("2. Показать все задачи");
    Console.WriteLine("3. Показать активные задачи (по приоритету)");
    Console.WriteLine("4. Отметить задачу выполненной");
    Console.WriteLine("5. Удалить задачу");
    Console.WriteLine("6. Статистика");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите действие: ");

    var input = Console.ReadLine();

    switch (input)
    {
        case "1":
            await HandleAddTaskAsync(taskService);
            break;
        case "2":
            await HandleShowAllAsync(taskService);
            break;
        case "3":
            await HandleShowActiveAsync(taskService);
            break;
        case "4":
            await HandleCompleteTaskAsync(taskService);
            break;
        case "5":
            await HandleRemoveTaskAsync(taskService);
            break;
        case "6":
            await HandleShowStatsAsync(taskService);
            break;
        case "0":
            Console.WriteLine("Выход...");
            return;
        default:
            Console.WriteLine("Неизвестная команда. Выберите пункт от 0 до 6.");
            break;
    }
}

static async Task HandleAddTaskAsync(TaskService service)
{
    Console.Write("Введите название задачи: ");
    var title = Console.ReadLine() ?? string.Empty;

    var priorities = Enum.GetValues<TaskPriority>();
    Console.WriteLine("Выберите приоритет:");
    for (var i = 0; i < priorities.Length; i++)
    {
        Console.WriteLine($"  {i + 1}. {priorities[i]}");
    }

    Console.Write($"Номер приоритета (1–{priorities.Length}): ");
    if (!int.TryParse(Console.ReadLine(), out var index) || index < 1 || index > priorities.Length)
    {
        Console.WriteLine("Ошибка: некорректный номер приоритета.");
        return;
    }

    var selectedPriority = priorities[index - 1];

    try
    {
        await service.AddTaskAsync(title, selectedPriority);
        Console.WriteLine("Задача успешно добавлена!");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Ошибка ввода: {ex.Message}");
    }
}

static async Task HandleShowAllAsync(TaskService service)
{
    var tasks = await service.GetAllAsync();
    if (tasks.Count == 0)
    {
        Console.WriteLine("Список задач пуст.");
        return;
    }

    Console.WriteLine("\nВсе задачи:");
    PrintTasks(tasks);
}

static async Task HandleShowActiveAsync(TaskService service)
{
    var tasks = await service.GetActiveByPriorityAsync();
    if (tasks.Count == 0)
    {
        Console.WriteLine("Активных задач нет!");
        return;
    }

    Console.WriteLine("\nАктивные задачи (по приоритету):");
    PrintTasks(tasks);
}

static async Task HandleCompleteTaskAsync(TaskService service)
{
    var tasks = await service.GetAllAsync();
    if (tasks.Count == 0)
    {
        Console.WriteLine("Список задач пуст.");
        return;
    }

    Console.WriteLine("\nВыберите задачу, чтобы отметить выполненной:");
    PrintTasks(tasks);

    Console.Write($"Номер задачи (1–{tasks.Count}): ");
    if (!int.TryParse(Console.ReadLine(), out var number) || number < 1 || number > tasks.Count)
    {
        Console.WriteLine("Ошибка: некорректный номер задачи.");
        return;
    }

    var target = tasks[number - 1];

    try
    {
        await service.CompleteTaskAsync(target.Id);
        Console.WriteLine($"Задача «{target.Title}» отмечена выполненной!");
    }
    catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
    {
        Console.WriteLine($"Не удалось завершить задачу: {ex.Message}");
    }
}

static async Task HandleRemoveTaskAsync(TaskService service)
{
    var tasks = await service.GetAllAsync();
    if (tasks.Count == 0)
    {
        Console.WriteLine("Список задач пуст, удалять нечего.");
        return;
    }

    Console.WriteLine("\nВыберите задачу для удаления:");
    PrintTasks(tasks);

    Console.Write($"Номер задачи (1–{tasks.Count}): ");
    if (!int.TryParse(Console.ReadLine(), out var number) || number < 1 || number > tasks.Count)
    {
        Console.WriteLine("Ошибка: некорректный номер задачи.");
        return;
    }

    var target = tasks[number - 1];
    var isRemoved = await service.RemoveTaskAsync(target.Id);

    Console.WriteLine(isRemoved
        ? $"Задача «{target.Title}» удалена."
        : "Не удалось найти задачу для удаления.");
}

static async Task HandleShowStatsAsync(TaskService service)
{
    var stats = await service.GetStatsAsync();
    Console.WriteLine("\n--- Статистика ---");
    Console.WriteLine($"Всего задач: {stats.Total}");
    Console.WriteLine($"Выполнено: {stats.Done}");
    Console.WriteLine($"Активных: {stats.Active}");
    Console.WriteLine($"Активных с приоритетом High: {stats.HighPriorityActive}");
}

static void PrintTasks(IReadOnlyList<WorkItem> tasks)
{
    for (var i = 0; i < tasks.Count; i++)
    {
        var t = tasks[i];
        var mark = t.IsDone ? "X" : " ";
        Console.WriteLine($"{i + 1}. [{mark}] [{t.Priority}] {t.Title} ({t.CreatedAt.ToLocalTime():dd.MM HH:mm})");
    }
}