namespace LargeNumberSummation.Tests;

[TestClass]
public sealed class IntegrationTests
{
    [TestMethod]
    public void CompleteWorkflow_FiftyGeneratedNumbers_ReturnsValidOutput()
    {
        var generator = new RandomNumberGenerator(new Random(42));

        SignedNumber[] numbers = generator.GenerateSequence(50);
        SignedNumber result = NumberCalculator.Sum(numbers);

        string output = result.GetLeadingDigits(10);

        Assert.HasCount(50, numbers);

        // Verify that the nth number contains exactly n digits.
        for (int i = 0; i < numbers.Length; i++)
        {
            Assert.AreEqual(i + 1, numbers[i].DigitCount);
        }

        // Exclude the minus sign when checking the digit count.
        string outputDigits = result.IsNegative
            ? output[1..]
            : output;

        Assert.AreEqual(
            Math.Min(10, result.DigitCount),
            outputDigits.Length);
            
        foreach (char digit in outputDigits)
        {
            Assert.IsTrue(digit >= '0' && digit <= '9');
        }

        Assert.AreEqual(
            result.IsNegative,
            output.StartsWith('-'));
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void CompleteWorkflow_FiftyMaximumMagnitudeNumbers_ReturnsExactResult(
        bool isNegative)
    {
        SignedNumber[] numbers = new SignedNumber[50];

        // Construct 9, 99, 999, ..., with the same sign.
        for (int i = 0; i < numbers.Length; i++)
        {
            int[] digits = new int[i + 1];

            Array.Fill(digits, 9);

            numbers[i] = new SignedNumber(digits, isNegative);
        }

        SignedNumber result = NumberCalculator.Sum(numbers);

        // The exact maximum magnitude contains 51 digits.
        string expectedMagnitude = new string('1', 48) + "060";

        string expectedResult = isNegative
            ? "-" + expectedMagnitude
            : expectedMagnitude;

        string expectedOutput = isNegative
            ? "-1111111111"
            : "1111111111";

        Assert.AreEqual(expectedResult, result.ToString());
        Assert.AreEqual(51, result.DigitCount);
        Assert.AreEqual(expectedOutput, result.GetLeadingDigits(10));
    }

    [TestMethod]
    public void CompleteWorkflow_AlternatingSigns_ReturnsExactResult()
    {
        SignedNumber[] numbers = new SignedNumber[50];

        // Construct 9, -99, 999, -9999, ...
        for (int i = 0; i < numbers.Length; i++)
        {
            int[] digits = new int[i + 1];

            Array.Fill(digits, 9);

            bool isNegative = i % 2 == 1;

            numbers[i] = new SignedNumber(digits, isNegative);
        }

        SignedNumber result = NumberCalculator.Sum(numbers);

        // Each consecutive pair contributes a negative power of ten
        // multiplied by nine: -90, -9000, -900000, ...
        string expectedMagnitude =
            string.Concat(Enumerable.Repeat("90", 25));

        Assert.AreEqual("-" + expectedMagnitude, result.ToString());
        Assert.AreEqual(50, result.DigitCount);
        Assert.IsTrue(result.IsNegative);
        Assert.AreEqual("-9090909090", result.GetLeadingDigits(10));
    }

    [TestMethod]
    public void CompleteWorkflow_SameSeed_ReturnsSameResult()
    {
        var firstGenerator =
            new RandomNumberGenerator(new Random(42));

        var secondGenerator =
            new RandomNumberGenerator(new Random(42));

        SignedNumber firstResult = NumberCalculator.Sum(
            firstGenerator.GenerateSequence(50));

        SignedNumber secondResult = NumberCalculator.Sum(
            secondGenerator.GenerateSequence(50));

        Assert.AreEqual(
            firstResult.ToString(),
            secondResult.ToString());

        Assert.AreEqual(
            firstResult.GetLeadingDigits(10),
            secondResult.GetLeadingDigits(10));
    }
}