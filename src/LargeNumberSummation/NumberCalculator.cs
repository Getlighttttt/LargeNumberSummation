namespace LargeNumberSummation;

/// <summary>
/// Performs exact arithmetic using arrays of decimal digits.
/// </summary>
public static class NumberCalculator
{
    /// <summary>
    /// Calculates the separate magnitude totals of positive
    /// and negative numbers using column accumulation.
    /// </summary>
    public static (
        SignedNumber PositiveTotal,
        SignedNumber NegativeTotal)
        CalculateMagnitudeTotals(SignedNumber[] numbers)
    {
        ArgumentNullException.ThrowIfNull(numbers);

        if (numbers.Length == 0)
        {
            var zero = new SignedNumber(new int[] { 0 }, false);
            return (zero, zero);
        }

        int capacity = CalculateAccumulatorCapacity(numbers);

        int[] positiveColumns = new int[capacity];
        int[] negativeColumns = new int[capacity];

        // Accumulate digits separately according to each number's sign.
        foreach (SignedNumber number in numbers)
        {
            int[] columns = number.IsNegative
                ? negativeColumns
                : positiveColumns;

            for (int i = 0; i < number.DigitCount; i++)
            {
                columns[i] += number.GetDigit(i);
            }
        }

        // Convert raw column sums into valid decimal digits.
        NormalizeColumns(positiveColumns);
        NormalizeColumns(negativeColumns);

        return (
            new SignedNumber(positiveColumns, false),
            new SignedNumber(negativeColumns, false)
        );
    }

    /// <summary>
    /// Determines a safe accumulator capacity based on the
    /// largest number and the number of input values.
    /// </summary>
    private static int CalculateAccumulatorCapacity(
        SignedNumber[] numbers)
    {
        int maxDigits = 0;

        foreach (SignedNumber number in numbers)
        {
            ArgumentNullException.ThrowIfNull(number);

            if (number.DigitCount > maxDigits)
            {
                maxDigits = number.DigitCount;
            }
        }

        // Determine how many decimal digits the input count contains.
        int count = numbers.Length;
        int extraDigits = 0;

        while (count > 0)
        {
            extraDigits++;
            count /= 10;
        }

        return maxDigits + extraDigits;
    }

    /// <summary>
    /// Normalizes non-negative column sums by propagating
    /// carries from the least significant digit.
    /// </summary>
    private static void NormalizeColumns(int[] columns)
    {
        for (int i = 0; i < columns.Length - 1; i++)
        {
            int carry = columns[i] / 10;

            columns[i] %= 10;
            columns[i + 1] += carry;
        }
    }
}