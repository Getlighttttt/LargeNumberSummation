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

    /// <summary>
    /// Calculates the exact signed sum of the supplied numbers.
    /// </summary>
    public static SignedNumber Sum(SignedNumber[] numbers)
    {
        var (positiveTotal, negativeTotal) =
            CalculateMagnitudeTotals(numbers);

        int comparison = CompareMagnitudes(
            positiveTotal, negativeTotal);

        // Equal positive and negative magnitudes cancel each other.
        if (comparison == 0)
        {
            return new SignedNumber(new int[] { 0 }, false);
        }

        // Subtract the smaller magnitude from the larger one.
        // The larger magnitude determines the final sign.
        if (comparison > 0)
        {
            return SubtractMagnitudes(
                positiveTotal, negativeTotal, false);
        }

        return SubtractMagnitudes(
            negativeTotal, positiveTotal, true);
    }

    /// <summary>
    /// Compares two absolute values without converting them
    /// to standard numeric types.
    /// </summary>
    private static int CompareMagnitudes(
        SignedNumber first,
        SignedNumber second)
    {
        // A normalized magnitude with more digits is always larger.
        if (first.DigitCount != second.DigitCount)
        {
            return first.DigitCount.CompareTo(second.DigitCount);
        }

        // Compare digits from most significant to least significant.
        for (int i = first.DigitCount - 1; i >= 0; i--)
        {
            int firstDigit = first.GetDigit(i);
            int secondDigit = second.GetDigit(i);

            if (firstDigit != secondDigit)
            {
                return firstDigit.CompareTo(secondDigit);
            }
        }

        return 0;
    }

    /// <summary>
    /// Subtracts the smaller magnitude from the larger magnitude
    /// and applies the specified result sign.
    /// </summary>
    private static SignedNumber SubtractMagnitudes(
        SignedNumber larger,
        SignedNumber smaller,
        bool isNegative)
    {
        int[] resultDigits = new int[larger.DigitCount];

        int borrow = 0;

        // Process digits from least significant to most significant.
        for (int i = 0; i < larger.DigitCount; i++)
        {
            int largerDigit = larger.GetDigit(i);

            // Missing higher digits of the smaller number are zero.
            int smallerDigit = i < smaller.DigitCount
                ? smaller.GetDigit(i)
                : 0;

            int difference = largerDigit - smallerDigit - borrow;

            // Borrow from the next column if the difference is negative.
            if (difference < 0)
            {
                difference += 10;
                borrow = 1;
            }
            else
            {
                borrow = 0;
            }

            resultDigits[i] = difference;
        }

        // SignedNumber removes unnecessary leading zeros.
        return new SignedNumber(resultDigits, isNegative);
    }
}