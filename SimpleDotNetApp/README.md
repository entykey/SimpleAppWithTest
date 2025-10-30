# Simple .NET 8 Calculator App

A clean .NET 8 console application with calculator functionality, ready for separate testing projects.

## Features

- Basic arithmetic operations (add, subtract, multiply, divide)
- Command-line interface
- Error handling
- Clean separation of concerns

## Build and Run

```bash
# Build the project
dotnet build
```

# Run with arguments
```bassh
dotnet run -- 10 add 5
dotnet run -- 20 div 4
dotnet run -- 6 mul 7
dotnet run -- 15 sub 8
```

## Operations
* add - Addition
* sub - Subtraction
* mul - Multiplication
* div - Division

## Testing
This project is designed to be tested with separate test projects (XUnit or NUnit).


## Step 5: Create solution file (optional but recommended)
```bash
# (run this outside of SimpleDotNetApp project)
dotnet new sln -n SimpleDotNetApp
dotnet sln add ./SimpleDotNetApp/SimpleDotNetApp.csproj
```

## For Future Test Project Creation
Sau này khi AI Agent muốn tạo test project, có thể dùng các lệnh:

### XUnit Test Project:

```bash
# Tạo test project (run this outside of SimpleDotNetApp project)
dotnet new xunit -n SimpleDotNetApp.Tests

# optional
dotnet sln add SimpleDotNetApp.Tests

# Thêm reference đến main project
cd SimpleDotNetApp.Tests
dotnet add reference ../SimpleDotNetApp/SimpleDotNetApp.csproj

# Chạy tests
dotnet test
dotnet test --verbosity normal
dotnet test --logger "console;verbosity=detailed"
```

### NUnit Test Project:

```bash
dotnet new nunit -n SimpleDotNetApp.Tests
dotnet sln add SimpleDotNetApp.Tests
cd SimpleDotNetApp.Tests
dotnet add reference ../SimpleDotNetApp.csproj
```
