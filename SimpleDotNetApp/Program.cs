using System;

namespace SimpleDotNetApp;

public class Calculator
{
    public int Add(int a, int b) => a + b;
    public int Subtract(int a, int b) => a - b;
    public int Multiply(int a, int b) => a * b;
    public double Divide(int a, int b) => b != 0 ? (double)a / b : throw new DivideByZeroException();
}

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== Simple .NET 8 Calculator App ===");
        
        if (args.Length == 3)
        {
            HandleCommandLineArgs(args);
        }
        else
        {
            ShowUsage();
        }
    }
    
    private static void HandleCommandLineArgs(string[] args)
    {
        try
        {
            var calculator = new Calculator();
            
            int a = int.Parse(args[0]);
            string operation = args[1].ToLower();
            int b = int.Parse(args[2]);
            
            double result = operation switch
            {
                "add" => calculator.Add(a, b),
                "sub" => calculator.Subtract(a, b),
                "mul" => calculator.Multiply(a, b),
                "div" => calculator.Divide(a, b),
                _ => throw new ArgumentException($"Unknown operation: {operation}")
            };
            
            Console.WriteLine($"Result: {a} {operation} {b} = {result}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
    
    private static void ShowUsage()
    {
        Console.WriteLine("\nUsage: dotnet run <number1> <operation> <number2>");
        Console.WriteLine("Operations: add, sub, mul, div");
        Console.WriteLine("\nExamples:");
        Console.WriteLine("  dotnet run 10 add 5");
        Console.WriteLine("  dotnet run 20 div 4");
        Console.WriteLine("  dotnet run 6 mul 7");
        Console.WriteLine("  dotnet run 15 sub 8");
    }
}






// using System;

// namespace SimpleDotNetApp;

// public class Calculator
// {
//     public int Add(int a, int b) => a + b;
//     public int Subtract(int a, int b) => a - b;
//     public int Multiply(int a, int b) => a * b;
//     public double Divide(int a, int b) => b != 0 ? (double)a / b : throw new DivideByZeroException();
// }

// public class Program
// {
//     public static void Main(string[] args)
//     {
//         Console.WriteLine("=== Simple .NET 8 Calculator App ===");
        
//         var calculator = new Calculator();
        
//         // Test the calculator
//         TestCalculator(calculator);
        
//         // Interactive mode if arguments provided
//         if (args.Length == 3)
//         {
//             HandleCommandLineArgs(calculator, args);
//         }
//         else
//         {
//             Console.WriteLine("\nUsage: dotnet run <number1> <operation> <number2>");
//             Console.WriteLine("Operations: add, sub, mul, div");
//         }
//     }
    
//     private static void TestCalculator(Calculator calculator)
//     {
//         Console.WriteLine("\n--- Running Tests ---");
        
//         // Test cases
//         var testCases = new[]
//         {
//             new { A = 5, B = 3, Operation = "add", Expected = "8" },
//             new { A = 10, B = 4, Operation = "sub", Expected = "6" },
//             new { A = 6, B = 7, Operation = "mul", Expected = "42" },
//             new { A = 15, B = 3, Operation = "div", Expected = "5" }
//         };
        
//         foreach (var test in testCases)
//         {
//             try
//             {
//                 string result = test.Operation switch
//                 {
//                     "add" => calculator.Add(test.A, test.B).ToString(),
//                     "sub" => calculator.Subtract(test.A, test.B).ToString(),
//                     "mul" => calculator.Multiply(test.A, test.B).ToString(),
//                     "div" => calculator.Divide(test.A, test.B).ToString(),
//                     _ => "Unknown operation"
//                 };
                
//                 string status = result == test.Expected ? "✓ PASS" : "✗ FAIL";
//                 Console.WriteLine($"{status}: {test.A} {test.Operation} {test.B} = {result} (expected: {test.Expected})");
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"✗ ERROR: {test.A} {test.Operation} {test.B} - {ex.Message}");
//             }
//         }
//     }
    
//     private static void HandleCommandLineArgs(Calculator calculator, string[] args)
//     {
//         try
//         {
//             int a = int.Parse(args[0]);
//             string operation = args[1].ToLower();
//             int b = int.Parse(args[2]);
            
//             double result = operation switch
//             {
//                 "add" => calculator.Add(a, b),
//                 "sub" => calculator.Subtract(a, b),
//                 "mul" => calculator.Multiply(a, b),
//                 "div" => calculator.Divide(a, b),
//                 _ => throw new ArgumentException($"Unknown operation: {operation}")
//             };
            
//             Console.WriteLine($"\nResult: {a} {operation} {b} = {result}");
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine($"Error: {ex.Message}");
//         }
//     }
// }