using Saq.backend;

var stack = new UsingArray<string>(5);
var option = String.Empty;

do
{
    Console.WriteLine("Choose an option:");
    Console.WriteLine("1. Push - Apilar");
    Console.WriteLine("2. Pop - Desapilar");
    Console.WriteLine("3. Peek - Ver Tope");
    Console.WriteLine("4. Exit");
    option = Console.ReadLine();
    switch (option)
    {
        case "1":
            Console.Write("Enter a value to push: ");
            var value = Console.ReadLine();
            stack.Push(value);
            Console.WriteLine($"Pushed: {value}");
            break;
        case "2":
            try
            {
                var poppedValue = stack.Pop();
                Console.WriteLine($"Popped: {poppedValue}");
                break;
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
                break;
            }

        case "3":
            try
            {
                var peekedValue = stack.Peek();
                Console.WriteLine($"Peeked: {peekedValue}");
                break;
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
                break;
            }

        case "4":
            Console.WriteLine("Exiting...");
            break;

        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
} while (option != "4");