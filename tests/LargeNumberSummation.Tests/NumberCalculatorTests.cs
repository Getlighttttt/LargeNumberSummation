namespace LargeNumberSummation.Tests;

[TestClass]
public sealed class NumberCalculatorTests
{
    [TestMethod]
    public void CalculateMagnitudeTotals_MixedSigns_SeparatesTotals()
    {
        SignedNumber[] numbers =
        {
            new SignedNumber(new int[] { 7 }, false),
            new SignedNumber(new int[] { 2, 3 }, true),
            new SignedNumber(new int[] { 5, 0, 1 }, false),
            new SignedNumber(new int[] { 1, 2, 8, 4 }, true),
            new SignedNumber(new int[] { 2, 4, 8, 3, 9 }, false)
        };

        var (positiveTotal, negativeTotal) =
            NumberCalculator.CalculateMagnitudeTotals(numbers);

        Assert.AreEqual("93954", positiveTotal.ToString());
        Assert.AreEqual("4853", negativeTotal.ToString());
    }

    [TestMethod]
    public void CalculateMagnitudeTotals_PositiveNumbers_ReturnsZeroNegativeTotal()
    {
        SignedNumber[] numbers =
        {
            new SignedNumber(new int[] { 3, 2, 1 }, false),
            new SignedNumber(new int[] { 6, 5, 4 }, false)
        };

        var (positiveTotal, negativeTotal) =
            NumberCalculator.CalculateMagnitudeTotals(numbers);

        Assert.AreEqual("579", positiveTotal.ToString());
        Assert.AreEqual("0", negativeTotal.ToString());
    }

    [TestMethod]
    public void CalculateMagnitudeTotals_NegativeNumbers_ReturnsZeroPositiveTotal()
    {
        SignedNumber[] numbers =
        {
            new SignedNumber(new int[] { 3, 2, 1 }, true),
            new SignedNumber(new int[] { 6, 5, 4 }, true)
        };

        var (positiveTotal, negativeTotal) =
            NumberCalculator.CalculateMagnitudeTotals(numbers);

        Assert.AreEqual("0", positiveTotal.ToString());
        Assert.AreEqual("579", negativeTotal.ToString());
        Assert.IsFalse(negativeTotal.IsNegative);
    }

    [TestMethod]
    public void CalculateMagnitudeTotals_MultipleCarries_NormalizesColumns()
    {
        SignedNumber[] numbers =
        {
            new SignedNumber(new int[] { 9 }, false),
            new SignedNumber(new int[] { 9, 9 }, false),
            new SignedNumber(new int[] { 9, 9, 9 }, false)
        };

        var (positiveTotal, negativeTotal) =
            NumberCalculator.CalculateMagnitudeTotals(numbers);

        Assert.AreEqual("1107", positiveTotal.ToString());
        Assert.AreEqual("0", negativeTotal.ToString());
    }

    [TestMethod]
    public void CalculateMagnitudeTotals_FiftyNines_HandlesLargeCarry()
    {
        SignedNumber[] numbers = new SignedNumber[50];

        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = new SignedNumber(new int[] { 9 }, false);
        }

        var (positiveTotal, negativeTotal) =
            NumberCalculator.CalculateMagnitudeTotals(numbers);

        Assert.AreEqual("450", positiveTotal.ToString());
        Assert.AreEqual("0", negativeTotal.ToString());
    }

    [TestMethod]
    public void CalculateMagnitudeTotals_FiftyDigitNumber_HandlesOverflow()
    {
        int[] digits = new int[50];
        Array.Fill(digits, 9);

        SignedNumber[] numbers =
        {
            new SignedNumber(digits, false),
            new SignedNumber(new int[] { 1 }, false)
        };

        var (positiveTotal, negativeTotal) =
            NumberCalculator.CalculateMagnitudeTotals(numbers);

        Assert.AreEqual(
            "1" + new string('0', 50),
            positiveTotal.ToString());

        Assert.AreEqual(51, positiveTotal.DigitCount);
        Assert.AreEqual("0", negativeTotal.ToString());
    }

    [TestMethod]
    public void CalculateMagnitudeTotals_EmptyArray_ReturnsZeroTotals()
    {
        var (positiveTotal, negativeTotal) =
            NumberCalculator.CalculateMagnitudeTotals(
                Array.Empty<SignedNumber>());

        Assert.AreEqual("0", positiveTotal.ToString());
        Assert.AreEqual("0", negativeTotal.ToString());
    }

    [TestMethod]
    public void CalculateMagnitudeTotals_NullArray_ThrowsException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() =>
        {
            NumberCalculator.CalculateMagnitudeTotals(null!);
        });
    }

    [TestMethod]
    public void Sum_MixedSigns_ReturnsCorrectResult()
    {
        SignedNumber[] numbers =
        {
            new SignedNumber(new int[] { 7 }, false),
            new SignedNumber(new int[] { 2, 3 }, true),
            new SignedNumber(new int[] { 5, 0, 1 }, false),
            new SignedNumber(new int[] { 1, 2, 8, 4 }, true),
            new SignedNumber(new int[] { 2, 4, 8, 3, 9 }, false)
        };

        SignedNumber result = NumberCalculator.Sum(numbers);

        Assert.AreEqual("89101", result.ToString());
        Assert.IsFalse(result.IsNegative);
    }

    [TestMethod]
    public void Sum_NegativeTotalIsLarger_ReturnsNegativeResult()
    {
        SignedNumber[] numbers =
        {
            new SignedNumber(new int[] { 0, 0, 3 }, false),
            new SignedNumber(new int[] { 0, 0, 5 }, true)
        };

        SignedNumber result = NumberCalculator.Sum(numbers);

        Assert.AreEqual("-200", result.ToString());
        Assert.IsTrue(result.IsNegative);
    }

    [TestMethod]
    public void Sum_EqualMagnitudes_ReturnsZero()
    {
        SignedNumber[] numbers =
        {
            new SignedNumber(new int[] { 9, 8, 7 }, false),
            new SignedNumber(new int[] { 9, 8, 7 }, true)
        };

        SignedNumber result = NumberCalculator.Sum(numbers);

        Assert.AreEqual("0", result.ToString());
        Assert.AreEqual(1, result.DigitCount);
        Assert.IsFalse(result.IsNegative);
    }

    [TestMethod]
    public void Sum_OnlyPositiveNumbers_ReturnsPositiveResult()
    {
        SignedNumber[] numbers =
        {
            new SignedNumber(new int[] { 3, 2, 1 }, false),
            new SignedNumber(new int[] { 6, 5, 4 }, false)
        };

        SignedNumber result = NumberCalculator.Sum(numbers);

        Assert.AreEqual("579", result.ToString());
    }

    [TestMethod]
    public void Sum_OnlyNegativeNumbers_ReturnsNegativeResult()
    {
        SignedNumber[] numbers =
        {
            new SignedNumber(new int[] { 3, 2, 1 }, true),
            new SignedNumber(new int[] { 6, 5, 4 }, true)
        };

        SignedNumber result = NumberCalculator.Sum(numbers);

        Assert.AreEqual("-579", result.ToString());
    }

    [TestMethod]
    public void Sum_BorrowAcrossMultipleZeros_ReturnsCorrectResult()
    {
        SignedNumber[] numbers =
        {
            new SignedNumber(new int[] { 0, 0, 0, 1 }, false),
            new SignedNumber(new int[] { 1 }, true)
        };

        SignedNumber result = NumberCalculator.Sum(numbers);

        Assert.AreEqual("999", result.ToString());
    }

    [TestMethod]
    public void Sum_DifferentDigitCounts_ComparesMagnitudesCorrectly()
    {
        SignedNumber[] numbers =
        {
            new SignedNumber(new int[] { 9, 9, 9 }, false),
            new SignedNumber(new int[] { 0, 0, 0, 1 }, true)
        };

        SignedNumber result = NumberCalculator.Sum(numbers);

        Assert.AreEqual("-1", result.ToString());
    }

    [TestMethod]
    public void Sum_SameDigitCount_ComparesMostSignificantDigits()
    {
        SignedNumber[] numbers =
        {
            new SignedNumber(new int[] { 2, 9, 3, 8, 5 }, false),
            new SignedNumber(new int[] { 9, 9, 1, 8, 5 }, true)
        };

        SignedNumber result = NumberCalculator.Sum(numbers);

        Assert.AreEqual("193", result.ToString());
    }

    [TestMethod]
    public void Sum_LargeNumbersWithCancellation_PreservesPrecision()
    {
        int[] firstDigits = new int[50];
        Array.Fill(firstDigits, 9);

        int[] secondDigits = new int[50];
        Array.Fill(secondDigits, 9);
        secondDigits[0] = 8;

        SignedNumber[] numbers =
        {
            new SignedNumber(firstDigits, false),
            new SignedNumber(secondDigits, true)
        };

        SignedNumber result = NumberCalculator.Sum(numbers);

        Assert.AreEqual("1", result.ToString());
    }

    [TestMethod]
    public void Sum_FiftyDigitNumberAndOne_ReturnsFiftyOneDigits()
    {
        int[] digits = new int[50];
        Array.Fill(digits, 9);

        SignedNumber[] numbers =
        {
            new SignedNumber(digits, false),
            new SignedNumber(new int[] { 1 }, false)
        };

        SignedNumber result = NumberCalculator.Sum(numbers);

        Assert.AreEqual("1" + new string('0', 50), result.ToString());
        Assert.AreEqual(51, result.DigitCount);
    }

    [TestMethod]
    public void Sum_EmptyArray_ReturnsZero()
    {
        SignedNumber result =
            NumberCalculator.Sum(Array.Empty<SignedNumber>());

        Assert.AreEqual("0", result.ToString());
        Assert.IsFalse(result.IsNegative);
    }

    [TestMethod]
    public void Sum_NullArray_ThrowsException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() =>
        {
            NumberCalculator.Sum(null!);
        });
    }
}