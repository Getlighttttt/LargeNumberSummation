# Large Number Summation

A C# console application for generating and summing 50 randomly generated signed integers with increasing digit lengths, without using arbitrary-precision arithmetic libraries.

## Objective

The application generates 50 random integers, where the first number contains one digit, the second contains two digits, and the last contains 50 digits.

Each number is generated according to the following rules:

- The most significant digit is randomly selected from 1 to 9.
- All remaining digits are randomly selected from 0 to 9.
- The sign of each number is randomly selected.
- The exact sum of all 50 numbers is calculated.
- Only the first 10 digits of the result are displayed by default, preserving the negative sign when applicable.

The implementation uses standard data types and does not rely on BigInteger or other arbitrary-precision arithmetic libraries.

## Implementation

### Number representation

Standard fixed-width integer types cannot represent arbitrary 50-digit integers. Floating-point types do not provide sufficient precision for exact arithmetic, particularly when positive and negative values cancel each other.

Each number is therefore represented by a SignedNumber object containing:

- An integer array storing individual decimal digits.
- A Boolean property representing the sign.
- A property providing the number of decimal digits.

Digits are stored in reverse order, with the least significant digit at index zero.

For example, the number -58392 is represented as:

```text
Digits:     [2, 9, 3, 8, 5]
IsNegative: true
```

This representation simplifies arithmetic operations because digits belonging to the same decimal position always share the same array index.

The constructor validates the digits, removes unnecessary leading zeros, normalizes negative zero and copies the input array to protect the internal representation.

### Random number generation

RandomNumberGenerator uses the standard System.Random class to generate individual digits and signs.

The most significant digit is generated separately to ensure that each number contains exactly the required number of digits.

The generator accepts a Random instance through its constructor, allowing deterministic generation when a fixed seed is provided.

### Summation algorithm

The calculation is performed using separate positive and negative column accumulators.

1. Determine the required accumulator capacity.
2. Accumulate the digits of positive numbers into one array.
3. Accumulate the absolute digits of negative numbers into another array.
4. Normalize both arrays using carry propagation.
5. Compare the resulting magnitudes.
6. Subtract the smaller magnitude from the larger magnitude.
7. Determine the final sign.

For example:

```text
Generated numbers:
    7
  -32
  105
-4821
93842

Positive magnitude: 93954
Negative magnitude:  4853

Result: 93954 - 4853 = 89101
```

This approach avoids repeatedly performing signed addition and subtraction on intermediate large-number results.

### Carry propagation

During accumulation, individual columns may contain values greater than 9.

Each column is normalized using integer division and the remainder operation:

```csharp
int carry = columns[i] / 10;
columns[i] %= 10;
columns[i + 1] += carry;
```

The carry is transferred to the next decimal position.

For 50 input numbers, the maximum raw column sum is 450. Including an incoming carry, a safe upper bound for an intermediate column value is 499.

All intermediate arithmetic operations therefore remain within the range of the standard int type.

### Magnitude comparison and subtraction

Magnitudes are compared first by their digit counts and then by individual digits, starting from the most significant digit.

The smaller magnitude is subtracted from the larger magnitude using decimal subtraction with borrowing.

The larger magnitude determines the final sign. If both magnitudes are equal, the result is zero.

### Output formatting

The complete sum is calculated before extracting its leading digits.

The GetLeadingDigits method returns the requested number of most significant decimal digits without rounding. If the result contains fewer digits than requested, the entire result is returned.

The negative sign is preserved and is not counted as a decimal digit.

## Complexity

Let:

- N be the number of input integers.
- D be the maximum number of digits in an input integer.
- T be the total number of input digits.

Column accumulation requires O(T) time.

Accumulator normalization, magnitude comparison and subtraction require O(D + log N) time.

The calculator therefore has an overall time complexity of:

O(T + D + log N)

Its auxiliary space complexity is:

O(D + log N)

For the sequence used in this application, D = N and the total number of digits is N(N + 1) / 2.

Consequently, the complete application has O(N²) time and space complexity when all generated numbers are stored in memory. The calculator itself requires O(N) auxiliary space for this sequence.

For 50 generated numbers, the total number of input digits is 1,275, and the maximum possible result contains 51 digits.

## Project structure

```text
LargeNumberSummation/
├── src/
│   └── LargeNumberSummation/
│       ├── LargeNumberSummation.csproj
│       ├── Program.cs
│       ├── SignedNumber.cs
│       ├── RandomNumberGenerator.cs
│       └── NumberCalculator.cs
├── tests/
│   └── LargeNumberSummation.Tests/
│       ├── LargeNumberSummation.Tests.csproj
│       ├── MSTestSettings.cs
│       ├── SignedNumberTests.cs
│       ├── RandomNumberGeneratorTests.cs
│       ├── NumberCalculatorTests.cs
│       └── IntegrationTests.cs
├── .gitignore
├── LargeNumberSummation.slnx
└── README.md
```

### Class responsibilities

| Class | Responsibility |
|---|---|
| SignedNumber | Number representation, validation and output formatting |
| RandomNumberGenerator | Generation of random signed integers |
| NumberCalculator | Column accumulation, normalization, magnitude comparison and subtraction |
| Program | Application entry point, argument processing and console output |

## Requirements

- .NET 10 SDK

## Build and run

Execute the following commands from the repository root.

### Build

```bash
dotnet build
```

### Run

```bash
dotnet run --project src/LargeNumberSummation
```

By default, the application generates a new sequence of numbers and displays only the leading 10 digits of the exact sum.

### Run with a fixed seed

```bash
dotnet run --project src/LargeNumberSummation -- --seed 42
```

A fixed seed allows the same sequence of numbers to be reproduced when using the same implementation and runtime.

### Verbose mode

```bash
dotnet run --project src/LargeNumberSummation -- --verbose
```

Verbose mode displays:

- The random seed.
- All 50 generated numbers.
- The complete exact sum.
- The number of digits in the result.
- The first 10 digits of the result.

### Fixed seed with verbose output

```bash
dotnet run --project src/LargeNumberSummation -- --seed 42 --verbose
```

Example result for seed 42:

```text
Full sum: -45247590889850659828454943984529922272948226623388
Result digit count: 50

First 10 digits:
-4524759088
```

Without verbose mode, the same seed produces:

```text
-4524759088
```

## Testing

The solution includes 56 automated test cases implemented using MSTest.

Run all tests:

```bash
dotnet test
```

The tests cover:

- Signed number construction and validation.
- Leading zero and negative zero normalization.
- Protection against external modification of digit arrays.
- Random number generation and digit constraints.
- Deterministic generation using fixed seeds.
- Separate positive and negative column accumulation.
- Multi-digit carry propagation.
- Magnitude comparison and subtraction with borrowing.
- Positive, negative and zero results.
- Cancellation of large numbers.
- Results containing 51 digits.
- Leading digit extraction and sign preservation.
- Integration of number generation, summation and formatting.

The integration tests also verify the exact results of maximum-magnitude sequences and sequences containing alternating signs.
