using System;
using System.Collections.Generic;
using MurzakKostantin1.TaskPlanner.Domain.Models;
using MurzakKostantin1.TaskPlanner.Domain.Models.Enums;
using MurzakKostantin1.TaskPlanner.Domain.Logic;

internal static class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== Task Planner Application ===");
        Console.WriteLine("Enter tasks. Type 'done' when finished.");

        var workItems = new List<WorkItem>();

        while (true)
        {
            Console.WriteLine("\n--- New Task ---");

            Console.Write("Enter title (or 'done' to finish): ");
            string title = Console.ReadLine()?.Trim();

            if (title.Equals("done", StringComparison.OrdinalIgnoreCase))
                break;

            var workItem = new WorkItem();
            workItem.Title = title;
            workItem.CreationDate = DateTime.Now;

            Console.Write("Description: ");
            workItem.Description = Console.ReadLine()?.Trim();

            while (true)
            {
                Console.Write("Due date (dd.MM.yyyy): ");
                string dueDateInput = Console.ReadLine()?.Trim();

                try
                {
                    workItem.DueDate = DateTime.Parse(dueDateInput);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid date format. Please use dd.MM.yyyy format.");
                }
            }

            while (true)
            {
                Console.Write("Priority (None/Low/Medium/High/Urgent): ");
                string priorityInput = Console.ReadLine()?.Trim();

                try
                {
                    workItem.Priority = (Priority)Enum.Parse(typeof(Priority), priorityInput, true);
                    break;
                }
                catch (ArgumentException)
                {
                    Console.WriteLine("Invalid priority. Please choose from: None, Low, Medium, High, Urgent.");
                }
            }

            while (true)
            {
                Console.Write("Complexity (None/Minutes/Hours/Days/Weeks): ");
                string complexityInput = Console.ReadLine()?.Trim();

                try
                {
                    
                    workItem.Complexity = (Complexity)Enum.Parse(typeof(Complexity), complexityInput, true);
                    break;
                }
                catch (ArgumentException)
                {
                    Console.WriteLine("Invalid complexity. Please choose from: None, Minutes, Hours, Days, Weeks.");
                }
            }

            Console.Write("Is completed? (yes/no): ");
            string completedInput = Console.ReadLine()?.Trim();
            workItem.IsCompleted = completedInput.Equals("yes", StringComparison.OrdinalIgnoreCase);

            workItems.Add(workItem);
            Console.WriteLine($"Task '{title}' added successfully!");
        }


        if (workItems.Count == 0)
        {
            Console.WriteLine("\nNo tasks were entered. Exiting...");
            return;
        }

        
        Console.WriteLine("\n--- Sorting tasks ---");
        var planner = new SimpleTaskPlanner();
        WorkItem[] sortedItems = planner.CreatePlan(workItems.ToArray());

        
        Console.WriteLine("\n=== Sorted Tasks ===");
        Console.WriteLine("(Sorted by: Priority ↓, Due Date ↑, Title A-Z)");
        Console.WriteLine("=====================================");

        for (int i = 0; i < sortedItems.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {sortedItems[i]}");
        }

        Console.WriteLine("\n=== Summary ===");
        Console.WriteLine($"Total tasks: {sortedItems.Length}");
        Console.WriteLine($"Completed: {Array.FindAll(sortedItems, item => item.IsCompleted).Length}");
        Console.WriteLine($"Pending: {Array.FindAll(sortedItems, item => !item.IsCompleted).Length}");

        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}