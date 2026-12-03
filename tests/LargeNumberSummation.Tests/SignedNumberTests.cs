namespace LargeNumberSummation.Tests;

[TestClass]
public sealed class SignedNumberTests
{
    [TestMethod]
    public void Constructor_PositiveNumber_StoresCorrectRepresentation()
    {
        var number = new SignedNumber(new int[] { 3, 2, 1 }, false);

        Assert.AreEqual(3, number.DigitCount);
        Assert.IsFalse(number.IsNegative);
        Assert.AreEqual("123", number.ToString());
    }

    [TestMethod]
    public void Constructor_NegativeNumber_PreservesSign()
    {
        var number = new SignedNumber(new int[] { 3, 2, 1 }, true);

        Assert.IsTrue(number.IsNegative);
        Assert.AreEqual("-123", number.ToString());
    }

    [TestMethod]
    public void Constructor_LeadingZeros_RemovesZeros()
    {
        var number = new SignedNumber(new int[] { 3, 2, 1, 0, 0 }, false);

        Assert.AreEqual(3, number.DigitCount);
        Assert.AreEqual("123", number.ToString());
    }

    [TestMethod]
    public void Constructor_NegativeZero_NormalizesToZero()
    {
        var number = new SignedNumber(new int[] { 0, 0 }, true);

        Assert.IsFalse(number.IsNegative);
        Assert.AreEqual(1, number.DigitCount);
        Assert.AreEqual("0", number.ToString());
    }

    [TestMethod]
    public void Constructor_InvalidDigit_ThrowsException()
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
        {
            new SignedNumber(new int[] { 1, 10, 3 }, false);
        });
    }

    [TestMethod]
    public void Constructor_EmptyArray_ThrowsException()
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
        {
            new SignedNumber(Array.Empty<int>(), false);
        });
    }

    [TestMethod]
    public void GetDigit_ValidIndex_ReturnsDigit()
    {
        var number = new SignedNumber(new int[] { 3, 2, 1 }, false);

        Assert.AreEqual(3, number.GetDigit(0));
        Assert.AreEqual(2, number.GetDigit(1));
        Assert.AreEqual(1, number.GetDigit(2));
    }

    [TestMethod]
    public void Constructor_ModifiedInputArray_DoesNotChangeNumber()
    {
        int[] digits = { 3, 2, 1 };

        var number = new SignedNumber(digits, false);

        digits[0] = 9;

        Assert.AreEqual("123", number.ToString());
    }

    [TestMethod]
    [DataRow(false, "1234567890")]
    [DataRow(true, "-1234567890")]
    public void GetLeadingDigits_LongNumber_ReturnsFirstTenDigits(
        bool isNegative, string expected)
    {
        int[] digits = { 5, 4, 3, 2, 1, 0, 9, 8, 7, 6, 5, 4, 3, 2, 1 };

        var number = new SignedNumber(digits, isNegative);

        Assert.AreEqual(expected, number.GetLeadingDigits(10));
    }

    [TestMethod]
    [DataRow(false, "123")]
    [DataRow(true, "-123")]
    public void GetLeadingDigits_ShortNumber_ReturnsEntireNumber(
        bool isNegative, string expected)
    {
        var number = new SignedNumber(new int[] { 3, 2, 1 }, isNegative);

        Assert.AreEqual(expected, number.GetLeadingDigits(10));
    }

    [TestMethod]
    public void GetLeadingDigits_ExactDigitCount_ReturnsEntireNumber()
    {
        int[] digits = { 0, 9, 8, 7, 6, 5, 4, 3, 2, 1 };

        var number = new SignedNumber(digits, false);

        Assert.AreEqual("1234567890", number.GetLeadingDigits(10));
    }

    [TestMethod]
    public void GetLeadingDigits_Zero_ReturnsZero()
    {
        var number = new SignedNumber(new int[] { 0 }, false);

        Assert.AreEqual("0", number.GetLeadingDigits(10));
    }

    [TestMethod]
    public void GetLeadingDigits_FiftyOneDigitNumber_ReturnsCorrectPrefix()
    {
        int[] digits = new int[51];
        digits[50] = 1;

        var number = new SignedNumber(digits, false);

        Assert.AreEqual("1000000000", number.GetLeadingDigits(10));
    }

    [TestMethod]
    public void GetLeadingDigits_OneDigitRequested_ReturnsFirstDigit()
    {
        var number = new SignedNumber(new int[] { 3, 2, 1 }, false);

        Assert.AreEqual("1", number.GetLeadingDigits(1));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void GetLeadingDigits_InvalidCount_ThrowsException(int count)
    {
        var number = new SignedNumber(new int[] { 3, 2, 1 }, false);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
        {
            number.GetLeadingDigits(count);
        });
    }
}