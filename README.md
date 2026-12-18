# SistemaBibliotecaTDD

Library domain core and console client built in **C# (.NET 8)** following **Test-Driven Development (TDD)** practices with **xUnit**.

## Architecture

The solution cleanly separates core domain logic from automated tests and the executable entry point:

```text
SistemaBibliotecaTDD.sln
├── LibraryCore/      # Domain models (Book, User, Loan) and business rules (LibraryService)
├── LibraryTests/     # xUnit test suite validating invariants and edge cases
└── LibraryClient/    # Console client consuming LibraryCore
```

## Verified Domain Rules (xUnit Suite)

`LibraryServiceTests` enforces business invariants across 12 unit tests covering both happy paths and failure boundaries:

- **Book Registration:** Validates positive copy counts and rejects duplicate book codes.
- **User Registration:** Rejects empty names and duplicate user codes.
- **Book Loans:** Creates active loans, decrements available copies, and throws on missing books, missing users, or zero stock.
- **Book Returns:** Closes active loans, restores available copies, and rejects returns when no active loan exists.

## Tech Stack

- **.NET 8** (`net8.0`, nullable reference types enabled)
- **xUnit 2.5** + **Coverlet** for unit testing and code coverage

## Running Tests & Client

```bash
# Run the full test suite
dotnet test

# Run tests with code coverage collection
dotnet test --collect:"XPlat Code Coverage"

# Run the console client
dotnet run --project LibraryClient
```
