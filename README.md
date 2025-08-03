# SportsProductApi.Tests

This project contains unit tests for the [SportsProductApi](https://github.com/your-username/SportsProductApi) application. It ensures the correctness of business logic in the service layer using xUnit and Moq.

---

## Technologies Used

- xUnit
- Moq
- FluentAssertions
- .NET 6 or 7
- Visual Studio 2022

---

## Folder Structure

```plaintext
SportsProductApi.Tests/
├── Services/
│   └── ProductServiceTests.cs
├── TestData/
│   └── ProductTestData.cs
├── SportsProductApi.Tests.csproj
└── README.md

How to Run Tests
- dotnet test SportsProductApi.Tests

Visual Studio
- Open the solution.
- Right-click SportsProductApi.Tests > Run Tests.
- View results in the Test Explorer.

What’s Covered
| Area    | Test Case Description                         |
| ------- | --------------------------------------------- |
| Service | Create product (valid & null input)           |
| Service | Get product by ID (existing and non-existing) |
| Service | Get all products                              |
| Service | Update product (valid and invalid ID)         |
| Service | Delete product (valid and invalid ID)         |
| Service | Add to stock / Decrement stock                |


Notes
 - All dependencies are mocked using Moq.
 - Assertion framework: FluentAssertions for expressive validation.
 - Tests are isolated from database context and do not require live API.

Author
Anurag Srivastava



