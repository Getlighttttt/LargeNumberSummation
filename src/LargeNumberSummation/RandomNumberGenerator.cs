namespace LargeNumberSummation;

/// <summary>
/// Generates random signed integers with a specified
/// number of decimal digits.
/// </summary>
public sealed class RandomNumberGenerator
{
    private readonly Random _random;

    public RandomNumberGenerator(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        _random = random;
    }

    /// <summary>
    /// Generates a random signed number containing
    /// exactly the specified number of digits.
    /// </summary>
    public SignedNumber Generate(int digitCount)
    {
        if (digitCount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(digitCount),
                "Digit count must be greater than zero.");
        }

        int[] digits = new int[digitCount];

        // The most significant digit cannot be zero.
        // Digits are stored in reverse order.
        digits[digitCount - 1] = _random.Next(1, 10);

        // Generate all remaining digits, including possible zeros.
        for (int i = 0; i < digitCount - 1; i++)
        {
            digits[i] = _random.Next(0, 10);
        }

        // Randomly select a positive or negative sign.
        bool isNegative = _random.Next(0, 2) == 1;

        return new SignedNumber(digits, isNegative);
    }

    /// <summary>
    /// Generates a sequence in which the nth number
    /// contains exactly n decimal digits.
    /// </summary>
    public SignedNumber[] GenerateSequence(int count)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count),
                "Count must be greater than zero.");
        }

        SignedNumber[] numbers = new SignedNumber[count];

        for (int i = 0; i < count; i++)
        {
            numbers[i] = Generate(i + 1);
        }

        return numbers;
    }
}