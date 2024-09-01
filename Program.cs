using ReservationSystem.Services;
using ReservationSystem.Util;

namespace ReservationSystem;

public class Program
{
    private static readonly ReservationService _service =
        new(new InMemoryReservationRepository());

    public static void Main()
    {
        Console.WriteLine("=== Restaurant Reservation System (C#/.NET Console) ===");
        Console.WriteLine("Commands: add | list | cancel | help | exit");

        while (true)
        {
            Console.Write("\n> ");
            var input = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(input)) continue;

            switch (input)
            {
                case "add":
                    HandleAdd();
                    break;
                case "list":
                    HandleList();
                    break;
                case "cancel":
                    HandleCancel();
                    break;
                case "help":
                    PrintHelp();
                    break;
                case "exit":
                    return;
                default:
                    Console.WriteLine("Unknown command. Type 'help' for options.");
                    break;
            }
        }
    }

    private static void HandleAdd()
    {
        Console.Write("Customer name: ");
        var name = Console.ReadLine() ?? "";

        Console.Write("Customer email: ");
        var email = Console.ReadLine() ?? "";

        Console.Write("Reservation date/time (e.g., 2025-09-15 19:30): ");
        var dtStr = Console.ReadLine() ?? "";

        if (!Validation.TryParseFutureDateTime(dtStr, out var when, out var dtErr))
        {
            Console.WriteLine($"Error: {dtErr}");
            return;
        }

        Console.Write("Party size: ");
        var partyStr = Console.ReadLine() ?? "";
        if (!Validation.TryParsePositiveInt(partyStr, out var party, out var partyErr))
        {
            Console.WriteLine($"Error: {partyErr}");
            return;
        }

        var result = _service.CreateReservation(name, email, when, party);
        if (result.Success)
            Console.WriteLine($" Created {result.Value}");
        else
            Console.WriteLine($" {result.Error}");
    }

    private static void HandleList()
    {
        var all = _service.ListReservations();
        if (all.Count == 0)
        {
            Console.WriteLine("No reservations found.");
            return;
        }

        Console.WriteLine("\nReservations:");
        foreach (var r in all) Console.WriteLine($"- {r}");
    }

    private static void HandleCancel()
    {
        Console.Write("Reservation ID to cancel: ");
        var idStr = Console.ReadLine() ?? "";
        if (!int.TryParse(idStr, out var id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        var result = _service.CancelReservation(id);
        Console.WriteLine(result.Success ? " Canceled." : $" {result.Error}");
    }

    private static void PrintHelp()
    {
        Console.WriteLine("""
        add     - create a new reservation
        list    - list all reservations
        cancel  - cancel a reservation by ID
        help    - show commands
        exit    - quit
        """);
    }
}
