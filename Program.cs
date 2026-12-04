
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace TaskManagementApp
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public bool IsCompleted { get; set; }
    }

    class Program
    {
        private static readonly string FilePath = "tasks.json";

        static void Main(string[] args)
        {
            List<TaskItem> tasks = LoadTasks();

            while (true)
            {
                Console.Clear();

                Console.WriteLine("================================");
                Console.WriteLine("       TASK MANAGEMENT APP");
                Console.WriteLine("================================");
                Console.WriteLine("1. Add Task");
                Console.WriteLine("2. View Tasks");
                Console.WriteLine("3. Complete Task");
                Console.WriteLine("4. Delete Task");
                Console.WriteLine("5. Exit");
                Console.Write("\nChoose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        AddTask(tasks);
                        break;

                    case "2":
                        ViewTasks(tasks);
                        break;

                    case "3":
                        CompleteTask(tasks);
                        break;

                    case "4":
                        DeleteTask(tasks);
                        break;

                    case "5":
                        SaveTasks(tasks);
                        Console.WriteLine("Thank you for using the application!");
                        return;

                    default:
                        Console.WriteLine("Invalid option!");
                        Pause();
                        break;
                }
            }
        }

        static void AddTask(List<TaskItem> tasks)
        {
            Console.Write("\nEnter task title: ");

            string title = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Task title cannot be empty.");
                Pause();
                return;
            }

            int nextId = tasks.Count == 0
                ? 1
                : tasks.Max(t => t.Id) + 1;

            TaskItem newTask = new TaskItem
            {
                Id = nextId,
                Title = title.Trim(),
                IsCompleted = false
            };

            tasks.Add(newTask);
            SaveTasks(tasks);

            Console.WriteLine("Task added successfully!");
            Pause();
        }

        static void ViewTasks(List<TaskItem> tasks)
        {
            Console.WriteLine("\n========== YOUR TASKS ==========");

            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks available.");
            }

            foreach (TaskItem task in tasks)
            {
                string status = task.IsCompleted
                    ? "Completed"
                    : "Pending";

                Console.WriteLine(
                    task.Id + ". " + task.Title + " - " + status);
            }

            Pause();
        }

        static void CompleteTask(List<TaskItem> tasks)
        {
            ViewTasksWithoutPause(tasks);

            Console.Write("\nEnter task ID to complete: ");

            int id;

            if (int.TryParse(Console.ReadLine(), out id))
            {
                TaskItem task = tasks.FirstOrDefault(t => t.Id == id);

                if (task != null)
                {
                    task.IsCompleted = true;
                    SaveTasks(tasks);
                    Console.WriteLine("Task completed successfully!");
                }
                else
                {
                    Console.WriteLine("Task not found.");
                }
            }
            else
            {
                Console.WriteLine("Please enter a valid ID.");
            }

            Pause();
        }

        static void DeleteTask(List<TaskItem> tasks)
        {
            ViewTasksWithoutPause(tasks);

            Console.Write("\nEnter task ID to delete: ");

            int id;

            if (int.TryParse(Console.ReadLine(), out id))
            {
                TaskItem task = tasks.FirstOrDefault(t => t.Id == id);

                if (task != null)
                {
                    tasks.Remove(task);
                    SaveTasks(tasks);
                    Console.WriteLine("Task deleted successfully!");
                }
                else
                {
                    Console.WriteLine("Task not found.");
                }
            }
            else
            {
                Console.WriteLine("Please enter a valid ID.");
            }

            Pause();
        }

        static void ViewTasksWithoutPause(List<TaskItem> tasks)
        {
            Console.WriteLine("\n========== YOUR TASKS ==========");

            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks available.");
                return;
            }

            foreach (TaskItem task in tasks)
            {
                string status = task.IsCompleted
                    ? "Completed"
                    : "Pending";

                Console.WriteLine(
                    task.Id + ". " + task.Title + " - " + status);
            }
        }

        static List<TaskItem> LoadTasks()
        {
            if (!File.Exists(FilePath))
            {
                return new List<TaskItem>();
            }

            try
            {
                string json = File.ReadAllText(FilePath);

                return JsonSerializer.Deserialize<List<TaskItem>>(json)
                    ?? new List<TaskItem>();
            }
            catch (JsonException)
            {
                Console.WriteLine("Unable to read tasks.json.");
                return new List<TaskItem>();
            }
        }

        static void SaveTasks(List<TaskItem> tasks)
        {
            string json = JsonSerializer.Serialize(
                tasks,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(FilePath, json);
        }

        static void Pause()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}
