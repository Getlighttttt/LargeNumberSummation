namespace LargeNumberSummation;

internal static class Program
{
    private const int NumberCount = 50;
    private const int OutputDigitCount = 10;

    private static void Main(string[] args)
    {
        int? seed = null;
        bool verbose = false;

        // Process optional command-line arguments.
        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--seed":
                    if (i + 1 >= args.Length ||
                        !int.TryParse(args[i + 1], out int parsedSeed))
                    {
                        Console.Error.WriteLine(
                            "The --seed option requires a valid integer.");
                        return;
                    }

                    seed = parsedSeed;
                    i++;
                    break;

                case "--verbose":
                    verbose = true;
                    break;

                default:
                    Console.Error.WriteLine(
                        $"Unknown argument: {args[i]}");
                    return;
            }
        }

        // Generate a seed when none is provided.
        int actualSeed = seed ?? Random.Shared.Next();

        var generator =
            new RandomNumberGenerator(new Random(actualSeed));

        // Generate signed numbers with digit lengths from 1 to 50.
        SignedNumber[] numbers =
            generator.GenerateSequence(NumberCount);

        // Calculate the complete exact sum.
        SignedNumber result = NumberCalculator.Sum(numbers);

        // Display additional information only in verbose mode.
        if (verbose)
        {
            Console.WriteLine($"Seed: {actualSeed}");
            Console.WriteLine();
            Console.WriteLine("Generated numbers:");

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"{i + 1,2}: {numbers[i]}");
            }

            Console.WriteLine();
            Console.WriteLine($"Full sum: {result}");
            Console.WriteLine(
                $"Result digit count: {result.DigitCount}");

            Console.WriteLine();
            Console.WriteLine("First 10 digits:");
        }

        // Display the required leading digits.
        Console.WriteLine(
            result.GetLeadingDigits(OutputDigitCount));
    }
}