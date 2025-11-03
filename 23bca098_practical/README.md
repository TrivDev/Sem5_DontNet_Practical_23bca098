# C# Projects Collection

This repository contains two C# projects demonstrating various programming concepts.

## Project 1 - Console Applications
- **Student Management**: A simple console application that demonstrates object-oriented programming with a Student class
- **Prime Number Checker**: A utility class to check if a number is prime using an optimized algorithm

### Features:
- Student class with properties (RollNo, Name, Marks)
- Display method to show student information
- Prime number checking algorithm
- Console-based user interface

## Project 2 - Windows Forms MDI Application
A Multiple Document Interface (MDI) application with the following features:

### Components:
- **Parent MDI Form**: Main container window with menu system
- **Add Student Form**: Child form for adding student information
- **View Student Form**: Child form displaying student list
- **Array Handler Form**: Demonstrates exception handling with array operations

### Features:
- Menu-driven interface
- Multiple child windows
- Exception handling for array operations
- Windows Forms controls (TextBox, Button, ListBox, etc.)

## How to Run

### Prerequisites:
- .NET 6.0 or later
- Windows OS (for Project 2)

### Compilation and Execution:

#### Project 1 (Console):
```bash
cd Project1
dotnet build
dotnet run
```

#### Project 2 (Windows Forms):
```bash
cd Project2
dotnet build
dotnet run
```

## Project Structure:
```
├── Project1/
│   ├── Project1.csproj
│   ├── Student.cs
│   └── PrimeChecker.cs
├── Project2/
│   ├── Project2.csproj
│   └── MDIApplication.cs
└── README.md
```

## Learning Objectives:
- Object-Oriented Programming concepts
- Windows Forms development
- MDI (Multiple Document Interface) applications
- Exception handling
- Menu systems and event handling
- Console application development