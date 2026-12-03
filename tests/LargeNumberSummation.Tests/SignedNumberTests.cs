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
}