namespace LargeNumberSummation.Tests;

[TestClass]
public sealed class RandomNumberGeneratorTests
{
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(10)]
    [DataRow(50)]
    public void Generate_ValidDigitCount_ReturnsCorrectLength(
        int digitCount)
    {
        var generator = new RandomNumberGenerator(new Random(42));

        SignedNumber number = generator.Generate(digitCount);

        Assert.AreEqual(digitCount, number.DigitCount);
    }

    [TestMethod]
    public void Generate_MostSignificantDigit_IsNotZero()
    {
        var generator = new RandomNumberGenerator(new Random(42));

        for (int i = 1; i <= 50; i++)
        {
            SignedNumber number = generator.Generate(i);

            int leadingDigit = number.GetDigit(
                number.DigitCount - 1);

            Assert.IsTrue(leadingDigit >= 1 && leadingDigit <= 9);
        }
    }

    [TestMethod]
    public void Generate_AllDigits_AreWithinValidRange()
    {
        var generator = new RandomNumberGenerator(new Random(42));

        SignedNumber number = generator.Generate(50);

        for (int i = 0; i < number.DigitCount; i++)
        {
            int digit = number.GetDigit(i);

            Assert.IsTrue(digit >= 0 && digit <= 9);
        }
    }

    [TestMethod]
    public void Generate_MultipleNumbers_ProducesBothSigns()
    {
        var generator = new RandomNumberGenerator(new Random(42));

        bool hasPositive = false;
        bool hasNegative = false;

        for (int i = 0; i < 100; i++)
        {
            SignedNumber number = generator.Generate(10);

            if (number.IsNegative)
            {
                hasNegative = true;
            }
            else
            {
                hasPositive = true;
            }
        }

        Assert.IsTrue(hasPositive);
        Assert.IsTrue(hasNegative);
    }

    [TestMethod]
    public void Generate_SameSeed_ProducesSameNumbers()
    {
        var first = new RandomNumberGenerator(new Random(42));
        var second = new RandomNumberGenerator(new Random(42));

        for (int i = 1; i <= 50; i++)
        {
            Assert.AreEqual(
                first.Generate(i).ToString(),
                second.Generate(i).ToString());
        }
    }

    [TestMethod]
    public void GenerateSequence_FiftyNumbers_ReturnsCorrectSequence()
    {
        var generator = new RandomNumberGenerator(new Random(42));

        SignedNumber[] numbers = generator.GenerateSequence(50);

        Assert.HasCount(50, numbers);

        for (int i = 0; i < numbers.Length; i++)
        {
            Assert.AreEqual(i + 1, numbers[i].DigitCount);
        }
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void Generate_InvalidDigitCount_ThrowsException(
        int digitCount)
    {
        var generator = new RandomNumberGenerator(new Random(42));

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
        {
            generator.Generate(digitCount);
        });
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void GenerateSequence_InvalidCount_ThrowsException(
        int count)
    {
        var generator = new RandomNumberGenerator(new Random(42));

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
        {
            generator.GenerateSequence(count);
        });
    }
}