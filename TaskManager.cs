// ============================================================
//  TaskManager.cs – Task Assistant with Reminders – Integration
// ============================================================
//
//  Manages the task list and reminders that were introduced in Part 2.
//  Enhanced here to integrate with the NLP processor and activity log.
//  Uses List<TaskItem> and Dictionary<string, string> as required.
// ============================================================

namespace CybersecurityAwarenessBot
{
    /// <summary>Represents a single task with optional reminder information.</summary>
    public class TaskItem
    {
        public int     Id           { get; init; }
        public string  Name         { get; set; }  = "";
        public bool    IsCompleted  { get; set; }  = false;
        public string? ReminderNote { get; set; }       // optional reminder text
        public DateTime CreatedAt   { get; init; } = DateTime.Now;

        public string StatusIcon => IsCompleted ? "✅" : "⬜";
    }

    /// <summary>
    /// Manages the user's task list and reminder associations.
    /// Fully integrated with NlpProcessor and ActivityLog.
    /// </summary>
    public class TaskManager
    {
        // ── Storage (List<TaskItem> as required by brief) ─────────────────
        private readonly List<TaskItem>               _tasks    = new();
        private          int                          _nextId   = 1;

        // ── Dictionary: task id → reminder description (brief requirement) ─
        private readonly Dictionary<int, string>      _reminders = new();

        // =================================================================
        //  Task Operations
        // =================================================================

        /// <summary>Adds a new task. Returns the new task.</summary>
        public TaskItem AddTask(string name)
        {
            string cleaned = CleanTaskName(name);
            var task = new TaskItem { Id = _nextId++, Name = cleaned };
            _tasks.Add(task);
            return task;
        }

        /// <summary>Sets a reminder note for a task (or creates a standalone reminder).</summary>
        public (TaskItem task, string reminder) AddTaskWithReminder(string name, string reminderText)
        {
            var task     = AddTask(name);
            string clean = CleanTaskName(reminderText.Length > 0 ? reminderText : name);
            _reminders[task.Id] = clean;
            task.ReminderNote   = clean;
            return (task, clean);
        }

        /// <summary>
        /// Adds a standalone reminder (creates a task under the hood so it's tracked).
        /// Returns the reminder description that was stored.
        /// </summary>
        public string AddReminder(string reminderText)
        {
            string clean = CleanTaskName(reminderText);
            var task     = new TaskItem { Id = _nextId++, Name = clean, ReminderNote = clean };
            _tasks.Add(task);
            _reminders[task.Id] = clean;
            return clean;
        }

        /// <summary>Marks the first incomplete task matching the name as done.</summary>
        public bool MarkComplete(string nameFragment)
        {
            var task = _tasks.FirstOrDefault(t =>
                !t.IsCompleted &&
                t.Name.Contains(nameFragment, StringComparison.OrdinalIgnoreCase));

            if (task == null) return false;
            task.IsCompleted = true;
            return true;
        }

        // =================================================================
        //  Display
        // =================================================================

        /// <summary>Returns a formatted task list for display in the chat.</summary>
        public string GetTaskList()
        {
            if (_tasks.Count == 0)
                return "You have no tasks yet. Say something like:\n" +
                       "  • \"Add a task to enable 2FA\"\n" +
                       "  • \"Remind me to update my password\"";

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine("  📋  YOUR TASK LIST");
            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

            foreach (var task in _tasks)
            {
                sb.Append($"  {task.StatusIcon}  {task.Id}. {task.Name}");
                if (_reminders.TryGetValue(task.Id, out string? reminder))
                    sb.Append($"\n        ⏰ Reminder: {reminder}");
                sb.AppendLine();
            }

            int pending   = _tasks.Count(t => !t.IsCompleted);
            int completed = _tasks.Count(t => t.IsCompleted);
            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine($"  Pending: {pending}  |  Completed: {completed}");
            sb.AppendLine($"\n  Say \"mark done [task name]\" to complete a task.");

            return sb.ToString();
        }

        // ── Counts ────────────────────────────────────────────────────────
        public int PendingCount   => _tasks.Count(t => !t.IsCompleted);
        public int CompletedCount => _tasks.Count(t => t.IsCompleted);
        public int TotalCount     => _tasks.Count;

        // =================================================================
        //  Helper
        // =================================================================

        private static string CleanTaskName(string raw)
        {
            string result = raw.Trim(' ', '.', ',', '!');
            // Capitalise first letter
            if (result.Length > 0)
                result = char.ToUpper(result[0]) + result[1..];
            return result;
        }
    }
}
