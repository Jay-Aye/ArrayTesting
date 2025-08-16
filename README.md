# Next Greater Element Algorithm

## What It Does

For each element in an array, find the first element to its right that is greater than the current element. If no such element exists, return -1.

## Examples

**Input:** `[2, 5, 1, 3, 2]`  
**Output:** `[5, -1, 3, -1, -1]`

**Input:** `[4, 2, 6, 1, 7]`  
**Output:** `[6, 6, 7, 7, -1]`

## Setup

### Prerequisites
- .NET Framework 4.8 or later
- Visual Studio or Visual Studio Code (optional)

### Getting Started
1. Clone or download this repository
2. Open a command prompt in the project folder
3. Build the project: `dotnet build`

## Running the Application

### Console Application
```bash
# Build and run
dotnet build
.\Arrays\bin\Debug\Arrays.exe
```

The app will:
- Ask you to enter an array of integers
- Accept spaces or commas as separators (e.g., "2 5 1 3 2" or "2,5,1,3,2")
- Show the result
- Ask if you want to try another array

### Example Usage
```
Enter an array of integers:
Input: 2 5 1 3 2
Input Array: [2, 5, 1, 3, 2]
Result: [5, -1, 3, -1, -1]
Would you like to try another array? (y/n): n
```

## Running Tests

```bash
# Run all tests
dotnet test

# Build and test
dotnet test --no-build
```

## Project Structure

```
Arrays/
├── Arrays/
│   ├── ArrayAlgorithms.cs    # Algorithm implementation
│   └── Program.cs            # Console application
├── Tests/
│   └── ArrayAlgorithmsTests.cs  # Unit tests
└── Arrays.sln                # Solution file
```
