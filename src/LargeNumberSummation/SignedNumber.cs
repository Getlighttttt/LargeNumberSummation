namespace LargeNumberSummation;

/// <summary>
/// Represents a signed integer using an array of decimal digits.
/// Digits are stored from least significant to most significant.
/// </summary>
public sealed class SignedNumber
{
    private readonly int[] _digits;

    public bool IsNegative { get; }

    public int DigitCount => _digits.Length;

    public SignedNumber(int[] digits, bool isNegative)
    {
        ArgumentNullException.ThrowIfNull(digits);

        if (digits.Length == 0)
        {
            throw new ArgumentException(
                "A number must contain at least one digit.",
                nameof(digits));
        }

        // Every array element must represent a single decimal digit.
        foreach (int digit in digits)
        {
            if (digit < 0 || digit > 9)
            {
                throw new ArgumentException(
                    "Digits must be between 0 and 9.",
                    nameof(digits));
            }
        }

        // Remove unnecessary zeros from the most significant end.
        int length = digits.Length;

        while (length > 1 && digits[length - 1] == 0)
        {
            length--;
        }

        // Copy the digits to protect the internal representation.
        _digits = new int[length];
        Array.Copy(digits, _digits, length);

        // Zero always has a non-negative representation.
        IsNegative = isNegative && !(length == 1 && _digits[0] == 0);
    }

    /// <summary>
    /// Returns the digit at the specified decimal position,
    /// starting with position zero for the units digit.
    /// </summary>
    public int GetDigit(int index)
    {
        return _digits[index];
    }
    
    /// <summary>
    /// Returns the requested number of leading decimal digits,
    /// preserving the sign of the number.
    /// </summary>
    public string GetLeadingDigits(int count)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count),
                "Digit count must be greater than zero.");
        }

        int digitsToReturn = Math.Min(count, DigitCount);
        int offset = IsNegative ? 1 : 0;

        char[] characters = new char[digitsToReturn + offset];

        if (IsNegative)
        {
            characters[0] = '-';
        }

        // Read only the requested digits from the most significant end.
        for (int i = 0; i < digitsToReturn; i++)
        {
            characters[offset + i] =
                (char)('0' + _digits[DigitCount - 1 - i]);
        }

        return new string(characters);
    }

    /// <summary>
    /// Converts the complete number to conventional decimal notation.
    /// </summary>
    public override string ToString()
    {
        return GetLeadingDigits(DigitCount);
    }
}